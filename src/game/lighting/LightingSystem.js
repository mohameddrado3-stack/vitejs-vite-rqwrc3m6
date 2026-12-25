import {Color3,DirectionalLight,GlowLayer,HemisphericLight,ShadowGenerator,Vector3} from '@babylonjs/core';
export class LightingSystem {
  constructor(scene) {
    this.scene=scene;
    this.ambient=new HemisphericLight('moon-fill',new Vector3(0,1,0),scene);
    this.ambient.intensity=.48;
    this.ambient.diffuse=new Color3(.42,.54,.7);
    this.ambient.groundColor=new Color3(.035,.045,.07);
    this.key=new DirectionalLight('moving-key-light',new Vector3(.2,-1,-.6),scene);
    this.key.intensity=2.25;
    this.key.diffuse=new Color3(1,.82,.55);
    this.key.specular=new Color3(1,.78,.48);
    this.shadows=new ShadowGenerator(1024,this.key);
    this.shadows.useBlurExponentialShadowMap=true;
    this.shadows.blurKernel=22;
    this.shadows.bias=.00065;
    this.shadows.normalBias=.025;
    this.shadows.darkness=.36;
    this.glow=new GlowLayer('sigil-glow',scene,{blurKernelSize:36,mainTextureFixedSize:512});
    this.glow.intensity=.62;
    this.angle=-Math.PI/2;
  }
  setAngle(angle){this.angle=angle;}
  update(focus){
    const direction=new Vector3(Math.cos(this.angle)*.95,-.48,Math.sin(this.angle)*.95).normalize();
    this.key.direction.copyFrom(direction);
    this.key.position.set(focus.x-direction.x*17,focus.y+18,focus.z-direction.z*17);
  }
  setPerformanceMode(enabled){
    this.glow.intensity=enabled?.25:.62;
    this.shadows.useBlurExponentialShadowMap=!enabled;
    this.shadows.darkness=enabled?.48:.36;
  }
  dispose(){this.shadows.dispose();this.glow.dispose();this.key.dispose();this.ambient.dispose();}
}