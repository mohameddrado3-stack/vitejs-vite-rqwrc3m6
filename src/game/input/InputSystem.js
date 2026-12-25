export class InputSystem {
  constructor(root,callbacks){
    this.root=root;this.callbacks=callbacks;this.keys=new Set();this.joystick={x:0,z:0};this.jumpQueued=false;
    this.bindKeyboard();this.bindJoystick();this.bindButtons();
  }
  bindKeyboard(){
    window.addEventListener('keydown',e=>{
      if(e.repeat)return;
      const key=e.key.toLowerCase();if(['arrowup','arrowdown','arrowleft','arrowright',' '].includes(key))e.preventDefault();
      if(key==='q')this.callbacks.rotate(-1);if(key==='e')this.callbacks.rotate(1);if(key===' ')this.jumpQueued=true;if(key==='escape')this.callbacks.pause();this.keys.add(key);
    },{passive:false});
    window.addEventListener('keyup',e=>this.keys.delete(e.key.toLowerCase()));
    window.addEventListener('blur',()=>this.keys.clear());
  }
  bindJoystick(){
    const base=this.root.querySelector('#joystick-base'),thumb=this.root.querySelector('#joystick-thumb');if(!base||!thumb)return;
    let pointerId=null;
    const update=e=>{
      const r=base.getBoundingClientRect(),cx=r.left+r.width/2,cy=r.top+r.height/2,max=r.width*.33;let dx=e.clientX-cx,dy=e.clientY-cy,l=Math.hypot(dx,dy);
      if(l>max){dx=dx/l*max;dy=dy/l*max;}this.joystick.x=dx/max;this.joystick.z=dy/max;thumb.style.transform=`translate(${dx}px,${dy}px)`;
    };
    base.addEventListener('pointerdown',e=>{e.preventDefault();pointerId=e.pointerId;base.setPointerCapture(pointerId);update(e);});
    base.addEventListener('pointermove',e=>{if(e.pointerId===pointerId)update(e);});
    const release=e=>{if(e.pointerId!==pointerId)return;pointerId=null;this.joystick.x=0;this.joystick.z=0;thumb.style.transform='translate(0,0)';};
    base.addEventListener('pointerup',release);base.addEventListener('pointercancel',release);
  }
  bindButtons(){
    this.root.querySelectorAll('[data-turn]').forEach(b=>b.addEventListener('pointerdown',e=>{e.preventDefault();this.callbacks.rotate(Number(b.dataset.turn));}));
    this.root.querySelector('#jump-button')?.addEventListener('pointerdown',e=>{e.preventDefault();this.jumpQueued=true;});
  }
  read(){
    const kx=(this.keys.has('d')||this.keys.has('arrowright')?1:0)-(this.keys.has('a')||this.keys.has('arrowleft')?1:0);
    const kz=(this.keys.has('s')||this.keys.has('arrowdown')?1:0)-(this.keys.has('w')||this.keys.has('arrowup')?1:0);
    const result={x:kx||this.joystick.x,z:kz||this.joystick.z,jump:this.jumpQueued};this.jumpQueued=false;return result;
  }
  dispose(){this.keys.clear();}
}