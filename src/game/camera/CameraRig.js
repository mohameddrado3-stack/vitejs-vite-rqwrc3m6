import {ArcRotateCamera,Vector3} from '@babylonjs/core';
export class CameraRig {
  constructor(scene,canvas,target){
    this.camera=new ArcRotateCamera('third-person-camera',-Math.PI/2-.48,1.08,15.5,new Vector3(0,1.1,0),scene);
    this.camera.lowerRadiusLimit=8.5;this.camera.upperRadiusLimit=23;this.camera.lowerBetaLimit=.66;this.camera.upperBetaLimit=1.36;
    this.camera.panningSensibility=0;this.camera.wheelPrecision=58;this.camera.pinchPrecision=75;this.camera.inertia=.82;
    this.camera.angularSensibilityX=1050;this.camera.angularSensibilityY=1250;this.camera.minZ=.12;this.camera.maxZ=80;
    this.camera.attachControl(canvas,true);this.target=target;this.cameraTarget=new Vector3(target.position.x,1.15,target.position.z);scene.activeCamera=this.camera;
  }
  update(dt){
    const desired=new Vector3(this.target.position.x,this.target.position.y+1.15,this.target.position.z);
    this.cameraTarget=Vector3.Lerp(this.cameraTarget,desired,Math.min(1,dt*4.2));this.camera.setTarget(this.cameraTarget);
  }
  dispose(){this.camera.detachControl();this.camera.dispose();}
}