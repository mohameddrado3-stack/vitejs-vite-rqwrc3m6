import {Color3,Engine,Scene} from '@babylonjs/core';
import {LEVELS,WORLD_BOUNDS} from '../levels/levels.js';
import {LightingSystem} from '../lighting/LightingSystem.js';
import {WorldBuilder} from '../world/WorldBuilder.js';
import {CharacterController} from '../character/CharacterController.js';
import {CameraRig} from '../camera/CameraRig.js';
import {ShadowPuzzle} from '../shadow/ShadowPuzzle.js';
import {InputSystem} from '../input/InputSystem.js';
import {AudioSystem} from '../audio/AudioSystem.js';

const SAVE_KEY='the-shade-progress-v2';
function readSave(){
  try{const v=JSON.parse(localStorage.getItem(SAVE_KEY)||'{}');return {unlocked:Math.max(1,Math.min(LEVELS.length,Number(v.unlocked)||1)),completed:Array.isArray(v.completed)?v.completed:[],performance:Boolean(v.performance)};}
  catch{return {unlocked:1,completed:[],performance:false};}
}
export class Game {
  constructor({canvas,hud}){
    this.canvas=canvas;this.hud=hud;this.engine=null;this.scene=null;this.world=null;this.player=null;this.camera=null;this.lighting=null;this.puzzle=null;this.input=null;
    this.audio=new AudioSystem();this.progress=readSave();this.levelIndex=0;this.angle=LEVELS[0].lightAngle;this.running=false;this.paused=false;this.completed=false;this.moves=0;this.lastStepAt=0;this.lastActive=0;this.performanceMode=this.progress.performance;this.disposed=false;
  }
  async init(){
    this.engine=new Engine(this.canvas,true,{preserveDrawingBuffer:false,stencil:true,antialias:true,powerPreference:'high-performance'},true);
    const mobile=matchMedia('(max-width: 800px)').matches;this.engine.setHardwareScalingLevel(this.performanceMode?1.65:(mobile?1.2:1));
    this.scene=new Scene(this.engine);this.scene.clearColor.set(.018,.027,.044,1);this.scene.fogMode=Scene.FOGMODE_EXP;this.scene.fogDensity=.0125;this.scene.fogColor=new Color3(.035,.05,.075);this.scene.skipPointerMovePicking=true;
    this.lighting=new LightingSystem(this.scene);const builder=new WorldBuilder(this.scene,this.lighting.shadows);this.world=builder.build();
    this.player=new CharacterController(this.scene,this.lighting.shadows,this.world.colliders,WORLD_BOUNDS);
    this.camera=new CameraRig(this.scene,this.canvas,this.player.root);this.puzzle=new ShadowPuzzle(this.world);
    this.input=new InputSystem(this.hud.root,{rotate:d=>this.rotateLight(d),pause:()=>this.pause()});
    this.loadLevel(0,false);this.running=false;this.hud.setMode('menu');this.world.update(0);
    this.engine.runRenderLoop(()=>{
      if(!this.scene||this.disposed)return;const dt=Math.min(.05,this.engine.getDeltaTime()/1000);this.update(dt);this.scene.render();
    });
    window.addEventListener('resize',this.handleResize);document.addEventListener('visibilitychange',this.handleVisibility);
  }
  handleResize=()=>this.engine?.resize();
  handleVisibility=()=>{if(document.hidden&&this.running)this.pause();};
  saveProgress(){localStorage.setItem(SAVE_KEY,JSON.stringify({unlocked:this.progress.unlocked,completed:this.progress.completed,performance:this.performanceMode}));}
  loadLevel(index,showToast=true){
    const i=Math.max(0,Math.min(LEVELS.length-1,index));if(i>=this.progress.unlocked)return;
    this.levelIndex=i;const level=LEVELS[i];this.angle=level.lightAngle;this.lighting.setAngle(this.angle);
    this.puzzle.setLevel(level);this.player.setPosition(level.start.x,level.start.z);this.completed=false;this.moves=0;this.lastActive=0;this.running=true;this.paused=false;
    this.hud.setMode('playing');this.hud.setLevel(level,i,this.progress);this.hud.updateStatus(0,level.sigils.length,false,0);this.audio.unlock();if(showToast)this.hud.toast('تم تحميل المنطقة الجديدة');
  }
  start(){this.audio.unlock();this.loadLevel(Math.min(this.levelIndex,this.progress.unlocked-1),false);}
  pause(){if(!this.running||this.completed||this.paused)return;this.paused=true;this.hud.showPanel('pause-panel');}
  resume(){if(this.completed)return;this.paused=false;this.running=true;this.hud.setMode('playing');this.audio.unlock();}
  returnToMenu(){this.running=false;this.paused=false;this.hud.setMode('menu');}
  restartLevel(){this.loadLevel(this.levelIndex,false);this.audio.tone(190,.16,'triangle',.08,-35);}
  nextLevel(){if(this.levelIndex+1<LEVELS.length&&this.levelIndex+1<this.progress.unlocked)this.loadLevel(this.levelIndex+1,false);else this.returnToMenu();}
  rotateLight(direction){if(!this.running||this.paused||this.completed)return;this.angle+=direction*Math.PI/2;this.lighting.setAngle(this.angle);this.moves++;this.audio.rotate();}
  jump(){if(this.running&&!this.paused&&!this.completed&&this.input)this.input.jumpQueued=true;}
  setPerformanceMode(enabled){
    this.performanceMode=enabled;this.engine?.setHardwareScalingLevel(enabled?1.65:(matchMedia('(max-width: 800px)').matches?1.2:1));
    this.lighting?.setPerformanceMode(enabled);this.progress.performance=enabled;this.saveProgress();this.hud.toast(enabled?'تم تفعيل وضع الأداء':'تم تفعيل الجودة المتوازنة');
  }
  update(dt){
    if(!this.scene)return;
    if(!this.paused&&this.running&&!this.completed){
      const raw=this.input.read();
      const alpha=this.camera.camera.alpha;
      const forwardX=-Math.cos(alpha),forwardZ=-Math.sin(alpha);
      const controls={x:(-forwardZ)*raw.x+forwardX*(-raw.z),z:forwardX*raw.x+forwardZ*(-raw.z),jump:raw.jump};
      const moving=this.player.update(dt,controls);
      if(moving&&performance.now()-this.lastStepAt>390){this.audio.step();this.lastStepAt=performance.now();}
      this.lighting.update(this.player.root.position);this.world.update(dt);this.camera.update(dt);
      const result=this.puzzle.update(this.player.root.position,this.angle);
      if(result.active>this.lastActive){this.audio.activate();this.hud.toast('النقش استجاب للظل');this.lastActive=result.active;}
      this.hud.updateStatus(result.active,result.total,result.complete,this.moves);
      if(result.complete){const level=LEVELS[this.levelIndex],distance=Math.hypot(this.player.root.position.x-level.exit.x,this.player.root.position.z-level.exit.z);if(distance<=2.55)this.completeLevel();}
    }else{this.world.update(dt);this.camera.update(dt);}
  }
  completeLevel(){
    if(this.completed)return;this.completed=true;this.running=false;const level=LEVELS[this.levelIndex];
    if(!this.progress.completed.includes(level.id))this.progress.completed.push(level.id);
    this.progress.unlocked=Math.max(this.progress.unlocked,Math.min(LEVELS.length,this.levelIndex+2));this.saveProgress();this.audio.portal();this.hud.showVictory(level,this.levelIndex,this.progress);
  }
  dispose(){
    this.disposed=true;document.removeEventListener('visibilitychange',this.handleVisibility);window.removeEventListener('resize',this.handleResize);
    this.input?.dispose();this.camera?.dispose();this.player?.dispose();this.lighting?.dispose();this.scene?.dispose();this.engine?.dispose();this.audio.dispose();
  }
}