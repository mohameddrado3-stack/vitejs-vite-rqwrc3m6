import { LEVELS } from './data/levels.js';
import { DIRS, SHADOW_OFFSETS, STORAGE_KEY } from './config.js';
import { getShadowTrace as traceShadow } from './logic/raycast.js';
import { validateLevels } from './logic/solver.js';
import { createAudioSystem } from './systems/audio.js';
import { createParticleSystem } from './systems/particles.js';
import { readProgress, writeProgress } from './systems/progress.js';
import { createRenderer } from './render/renderer.js';
import { bindGameplayInput } from './input/controls.js';
import { createToastService, updateHud as updateHudDOM, renderLevelCards as renderLevelCardsUI } from './ui/ui.js';

export function bootGame(){
const $=id=>document.getElementById(id);
const canvas=$('world');const sceneCanvas=document.createElement('canvas');
const reducedQuery=window.matchMedia&&window.matchMedia('(prefers-reduced-motion: reduce)');

let state={levelIndex:0,charPos:{x:1,y:3},lightDir:0,pressedButtons:new Set(),won:false,moves:0};
let progress={unlocked:1,best:{},completed:[],lastLevel:0};
let settings={sfx:true,music:true,reduced:!!(reducedQuery&&reducedQuery.matches),performance:false};
const audio=createAudioSystem(()=>settings);
const {unlockAudio,tone,startMusic,stopMusic,effect}=audio;
const particleSystem=createParticleSystem(()=>settings,cellCenter);
const {emit,draw:drawParticles}=particleSystem;
const showToast=createToastService($);

let history=[],active=false,paused=false,inputLocked=false,anim=null,queuedAction=null,doorOpenAt=0,renderer=null;
let view={w:0,h:0,dpr:1,cell:48,boardX:0,boardY:0,boardW:0,boardH:0};
let ambient=[],camera={scale:1,target:1,shake:0,shakePhase:0};
function currentLevel(){return LEVELS[state.levelIndex]}
function key(x,y){return x+','+y}
function has(list,x,y){return list.some(p=>p.x===x&&p.y===y)}
function inBounds(x,y,l=currentLevel()){return x>=0&&y>=0&&x<l.width&&y<l.height}
function allButtonsPressed(s=state,l=currentLevel()){return s.pressedButtons.size===l.buttons.length}
function getShadowTrace(pos=state.charPos,dir=state.lightDir,l=currentLevel()){return traceShadow(pos,dir,l,SHADOW_OFFSETS)}
function getShadowPos(pos=state.charPos,dir=state.lightDir,l=currentLevel()){return getShadowTrace(pos,dir,l).pos}
function applyButtons(s,l=currentLevel()){
 const p=getShadowPos(s.charPos,s.lightDir,l);
 if(!p)return false;
 let changed=false;
 for(const b of l.buttons)if(p.x===b.x&&p.y===b.y&&!s.pressedButtons.has(b.id)){s.pressedButtons.add(b.id);changed=true}
 return changed;
}
function canCharMove(dx,dy){
 const l=currentLevel(),nx=state.charPos.x+dx,ny=state.charPos.y+dy;
 if(!inBounds(nx,ny,l)||has(l.walls,nx,ny))return false;
 if(!allButtonsPressed()&&has(l.doors,nx,ny))return false;
 return true;
}
function cloneState(){return{charPos:{x:state.charPos.x,y:state.charPos.y},lightDir:state.lightDir,pressedButtons:new Set(state.pressedButtons),won:state.won,moves:state.moves}}
function restoreState(s){state.charPos={...s.charPos};state.lightDir=s.lightDir;state.pressedButtons=new Set(s.pressedButtons);state.won=s.won;state.moves=s.moves}
function pushHistory(){history.push(cloneState());if(history.length>250)history.shift()}
function updateHud(){updateHudDOM({level:currentLevel(),state,dirs:DIRS,getById:$})}
function saveProgress(){writeProgress(STORAGE_KEY,progress,state,settings)}
function loadProgress(){const saved=readProgress(STORAGE_KEY,LEVELS.length);Object.assign(progress,saved.progress);Object.assign(settings,saved.settings);syncSettings()}
function syncSettings(){
 [['sfxToggle','sfx'],['musicToggle','music'],['motionToggle','reduced'],['performanceToggle','performance']].forEach(([id,k])=>{$(id).classList.toggle('on',!!settings[k])});
}
function setTransition(oldChar,oldShadow,kind,oldDir=null){
 const newShadow=getShadowPos();
 anim={start:performance.now(),duration:settings.reduced?1:(kind==='turn'?245:205),fromChar:{...oldChar},toChar:{...state.charPos},fromShadow:oldShadow?{...oldShadow}:null,toShadow:newShadow?{...newShadow}:null,fromDir:oldDir==null?state.lightDir:oldDir,toDir:state.lightDir,kind};
 inputLocked=true;
}
function bufferAction(type,values){if(!queuedAction)queuedAction={type,values,at:performance.now()}}
function moveChar(dx,dy){
 if(!active||paused||state.won)return;
 if(inputLocked){bufferAction('move',[dx,dy]);return;}
 if(!canCharMove(dx,dy)){effect('block');camera.shake=settings.reduced?0:3;emit(state.charPos.x+dx,state.charPos.y+dy,'#9ba8b8',5,.45);return}
 const oldChar={...state.charPos},oldShadow=getShadowPos(),wasOpen=allButtonsPressed();pushHistory();state.charPos={x:oldChar.x+dx,y:oldChar.y+dy};state.moves++;const changed=applyButtons(state);effect('move');
 if(changed){effect('button');const p=getShadowPos();if(p)emit(p.x,p.y,'#38e0ac',22,1.2);updateHud()}
 if(!wasOpen&&allButtonsPressed()){effect('door');doorOpenAt=performance.now();currentLevel().doors.forEach(d=>emit(d.x,d.y,'#39e5b0',28,1.15))}
 const nextShadow=getShadowPos();if(oldShadow&&!nextShadow)tone(155,.12,'triangle',.025);
 setTransition(oldChar,oldShadow,'move');if(checkWin())return;updateHud();
}
function rotateLight(delta){
 if(!active||paused||state.won)return;
 if(inputLocked){bufferAction('turn',[delta]);return;}
 const oldChar={...state.charPos},oldShadow=getShadowPos(),oldDir=state.lightDir,wasOpen=allButtonsPressed();pushHistory();state.lightDir=(state.lightDir+delta+4)%4;state.moves++;const changed=applyButtons(state);effect('turn');
 if(changed){effect('button');const p=getShadowPos();if(p)emit(p.x,p.y,'#38e0ac',24,1.2)}
 if(!wasOpen&&allButtonsPressed()){effect('door');doorOpenAt=performance.now();currentLevel().doors.forEach(d=>emit(d.x,d.y,'#39e5b0',28,1.15))}
 const nextShadow=getShadowPos();if(oldShadow&&!nextShadow)tone(155,.12,'triangle',.025);
 setTransition(oldChar,oldShadow,'turn',oldDir);updateHud();if(checkWin())return;
}
function checkWin(){
 const g=currentLevel().goal;if(state.charPos.x===g.x&&state.charPos.y===g.y&&allButtonsPressed()){state.won=true;active=false;effect('win');emit(g.x,g.y,'#fff1c7',settings.performance?25:55,2);setTimeout(()=>showWin(),540);return true}return false;
}
function undo(){
 if(!active||paused||inputLocked||!history.length||state.won)return;
 const oldChar={...state.charPos},oldShadow=getShadowPos(),previous=history.pop();restoreState(previous);effect('turn');setTransition(oldChar,oldShadow,'undo');updateHud();saveProgress();
}
function loadLevel(index){
 state.levelIndex=Math.max(0,Math.min(LEVELS.length-1,index));const l=currentLevel();queuedAction=null;doorOpenAt=0;renderer?.markDirty();
 state.charPos={...l.start};state.lightDir=0;state.pressedButtons=new Set();state.won=false;state.moves=0;history=[];anim=null;inputLocked=false;paused=false;active=true;
 applyButtons(state);updateHud();saveProgress();emit(l.start.x,l.start.y,'#f5b942',28,1.5);
 $('mainScreen').classList.add('hidden');$('levelsScreen').classList.add('hidden');$('pauseScreen').classList.add('hidden');$('winScreen').classList.add('hidden');$('hud').style.display='block';$('hud').classList.toggle('mobile',window.innerWidth<=800);
 camera.scale=.97;camera.target=1;
}
function restart(){if(!active&&!state.won)return;loadLevel(state.levelIndex);showToast('تمت إعادة الغرفة');}
function showWin(){
 $('hud').style.display='none';$('winLevelName').textContent=currentLevel().ar+' · '+currentLevel().name;$('winMoves').textContent=state.moves;
 const old=progress.best[state.levelIndex];if(old==null||state.moves<old)progress.best[state.levelIndex]=state.moves;
 if(!progress.completed.includes(state.levelIndex))progress.completed.push(state.levelIndex);
 progress.unlocked=Math.max(progress.unlocked,Math.min(LEVELS.length,state.levelIndex+2));$('winBest').textContent=progress.best[state.levelIndex];
 $('nextLevelBtn').textContent=state.levelIndex===LEVELS.length-1?'العودة للبداية ←':'الغرفة التالية ←';saveProgress();$('winScreen').classList.remove('hidden');
}
function nextLevel(){if(state.levelIndex===LEVELS.length-1){progress.unlocked=LEVELS.length;loadLevel(0)}else loadLevel(state.levelIndex+1)}
function startGame(){unlockAudio();loadLevel(Math.min(progress.lastLevel,progress.unlocked-1))}
function openPause(){if(!active||state.won)return;paused=true;queuedAction=null;if(musicNodes&&audioCtx)musicNodes.master.gain.setTargetAtTime(.0001,audioCtx.currentTime,.08);$('pauseScreen').classList.remove('hidden')}
function closePause(){paused=false;if(musicNodes&&audioCtx&&settings.music)musicNodes.master.gain.setTargetAtTime(.012,audioCtx.currentTime,.18);$('pauseScreen').classList.add('hidden')}
function openLevels(){renderLevelCards();$('levelsScreen').classList.remove('hidden')}
function renderLevelCards(){renderLevelCardsUI({levels:LEVELS,progress,getById:$,onSelect:i=>{if(i<progress.unlocked){unlockAudio();loadLevel(i)}}})}
function showHint(){
 const l=currentLevel();const idx=Math.min(2,Math.floor(state.moves/5));showToast('تلميح '+(idx+1)+' · '+l.hint[idx]);
}
function closeScreens(){['levelsScreen','settingsScreen','pauseScreen','winScreen'].forEach(id=>$(id).classList.add('hidden'))}
function toggleSetting(key){settings[key]=!settings[key];syncSettings();if(key==='music'){if(settings.music){unlockAudio();startMusic()}else stopMusic()}if(key==='performance')resize();saveProgress()}
function rebuildStaticScene(){
 if(!view.w||!view.h)return;sceneCtx.setTransform(view.dpr,0,0,view.dpr,0,0);
 const previous=ctx;ctx=sceneCtx;
 try{ctx.clearRect(0,0,view.w,view.h);drawArchitecture();const l=currentLevel();for(let y=0;y<l.height;y++)for(let x=0;x<l.width;x++)drawFloor(l,x,y);l.walls.forEach(p=>drawWall(p.x,p.y));(l.mirrors||[]).forEach(m=>drawMirror(m,0));(l.lenses||[]).forEach(p=>drawLens(p,0))}
 finally{ctx=previous}
 staticDirty=false;
}
function resize(){
 ambient.length=0;
 const r=canvas.getBoundingClientRect();view.w=r.width;view.h=r.height;view.dpr=Math.min(window.devicePixelRatio||1,settings.performance?1.25:2);
 canvas.width=Math.round(r.width*view.dpr);canvas.height=Math.round(r.height*view.dpr);ctx.setTransform(view.dpr,0,0,view.dpr,0,0);
 sceneCanvas.width=canvas.width;sceneCanvas.height=canvas.height;sceneCtx.setTransform(view.dpr,0,0,view.dpr,0,0);staticDirty=true;
 for(let i=0;i<45;i++)ambient.push({x:Math.random()*view.w,y:Math.random()*view.h,r:.5+Math.random()*1.5,vx:(Math.random()-.5)*.12,vy:-.08-Math.random()*.18,a:.12+Math.random()*.35});
}
function cellCenter(x,y){return{x:view.boardX+(x+.5)*view.cell,y:view.boardY+(y+.5)*view.cell}}
function completeAnimation(time){
 anim=null;inputLocked=false;
 if(queuedAction&&time-queuedAction.at<320&&!state.won&&!paused){
  const queued=queuedAction;queuedAction=null;
  if(queued.type==='move')moveChar(...queued.values);else rotateLight(...queued.values);
 }else queuedAction=null;
}
function setupControls(){
 bindGameplayInput({moveChar,rotateLight,undo,restart,openPause,closePause,isActive:()=>active,isPaused:()=>paused,unlockAudio});
 $('undoBtn').onclick=$('undoTop').onclick=undo;$('restartBtn').onclick=$('restartTop').onclick=restart;$('pauseTop').onclick=openPause;
 $('hintBtn').onclick=showHint;$('continueBtn').onclick=startGame;$('levelsBtn').onclick=openLevels;
 $('settingsBtn').onclick=()=>$('settingsScreen').classList.remove('hidden');
 $('resumeBtn').onclick=closePause;$('pauseRestartBtn').onclick=restart;$('pauseLevelsBtn').onclick=()=>{closePause();openLevels()};
 $('pauseHomeBtn').onclick=()=>{closePause();active=false;$('hud').style.display='none';$('mainScreen').classList.remove('hidden')};
 $('nextLevelBtn').onclick=nextLevel;$('replayBtn').onclick=restart;$('winMapBtn').onclick=()=>{$('winScreen').classList.add('hidden');openLevels()};
 $('sfxToggle').onclick=()=>toggleSetting('sfx');$('musicToggle').onclick=()=>toggleSetting('music');$('motionToggle').onclick=()=>toggleSetting('reduced');$('performanceToggle').onclick=()=>toggleSetting('performance');
 $('resetProgressBtn').onclick=()=>{if(confirm('هل تريد مسح التقدم المحفوظ؟')){Object.assign(progress,{unlocked:1,best:{},completed:[],lastLevel:0});saveProgress();renderLevelCards();showToast('تم مسح التقدم المحفوظ')}};
 document.querySelectorAll('[data-close]').forEach(b=>b.onclick=()=>$(b.dataset.close).classList.add('hidden'));
 window.addEventListener('resize',()=>{renderer?.resize();$('hud').classList.toggle('mobile',window.innerWidth<=800)},{passive:true});
 document.addEventListener('visibilitychange',()=>{if(document.hidden&&active&&!state.won)openPause();if(document.hidden&&audioContextIsRunning())suspendAudio()});
}
function audioContextIsRunning(){return audio.contextState()==='running'}
function suspendAudio(){audio.suspend()}
function init(){
 loadProgress();
 renderer=createRenderer({canvas,sceneCanvas,view,state,settings,camera,ambient,currentLevel,allButtonsPressed,getShadowPos,getShadowTrace,cellCenter,drawParticles,getAnim:()=>anim,completeAnimation,getDoorOpenAt:()=>doorOpenAt});
 setupControls();renderer.resize();
 const checks=validateLevels(LEVELS,SHADOW_OFFSETS);console.table(checks);
 const failures=checks.filter(v=>!v.solvable);if(failures.length)console.error('Unsolvable level definitions:',failures);
 $('continueBtn').textContent=progress.completed.length?'متابعة الرحلة':'ابدأ الرحلة';
 if(reducedQuery)reducedQuery.addEventListener?.('change',e=>{settings.reduced=e.matches;saveProgress()});
 renderer.start();
}
init();