import {distance2D,projectShadow} from './ShadowMath.js';
export class ShadowPuzzle {
  constructor(world){this.world=world;this.level=null;this.active=new Set();this.shadowPoint={x:0,z:0};}
  setLevel(level){this.level=level;this.active.clear();this.world.setLevel(level);this.world.setPortalOpen(false);}
  update(playerPosition,angle){
    if(!this.level)return {active:0,total:0,complete:false,shadow:this.shadowPoint};
    this.shadowPoint=projectShadow(playerPosition,angle,4.1);
    this.level.sigils.forEach((sigil,index)=>{
      if(!this.active.has(index)&&distance2D(this.shadowPoint,sigil)<=1.05){this.active.add(index);this.world.setSigilState(index,true);}
    });
    const complete=this.active.size===this.level.sigils.length;this.world.setPortalOpen(complete);
    return {active:this.active.size,total:this.level.sigils.length,complete,shadow:this.shadowPoint};
  }
}