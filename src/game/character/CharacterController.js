import {Color3,MeshBuilder,StandardMaterial,TransformNode,Vector3} from '@babylonjs/core';
function makeMat(scene,name,diffuse,emissive='#000000'){
  const m=new StandardMaterial(name,scene);m.diffuseColor=Color3.FromHexString(diffuse);m.emissiveColor=Color3.FromHexString(emissive);
  m.specularColor=new Color3(.72,.68,.55);m.specularPower=96;return m;
}
export class CharacterController {
  constructor(scene,shadows,colliders,bounds){
    this.scene=scene;this.colliders=colliders;this.bounds=bounds;this.root=new TransformNode('shade-wanderer',scene);
    this.root.position.set(0,0,4);this.velocity=new Vector3(0,0,0);this.verticalVelocity=0;this.grounded=true;
    this.walkPhase=0;this.moveSpeed=5.1;this.radius=.48;this.parts=[];this.legs=[];this.arms=[];
    this.materials={cloak:makeMat(scene,'obsidian-cloak','#111a28'),armor:makeMat(scene,'midnight-armor','#27374b'),
      gold:makeMat(scene,'aged-gold','#a87936','#33200a'),mask:makeMat(scene,'faceless-mask','#080e17'),
      eyes:makeMat(scene,'ember-eyes','#ffc66e','#d77c2c'),cloth:makeMat(scene,'blue-shadow-cloth','#1b4c69','#092a40')};
    this.buildModel(shadows);
  }
  buildModel(shadows){
    this.add(MeshBuilder.CreateCylinder('flowing-mantle',{height:1.55,diameterTop:.56,diameterBottom:1.28,tessellation:10},this.scene),0,.95,-.08,this.materials.cloak);
    this.torso=this.add(MeshBuilder.CreateSphere('armored-torso',{diameter:1,segments:16},this.scene),0,1.25,.02,this.materials.armor);
    this.torso.scaling.set(.46,.72,.34);
    const chest=this.add(MeshBuilder.CreateBox('chest-sigil',{width:.34,height:.48,depth:.08},this.scene),0,1.34,.34,this.materials.gold);chest.rotation.z=.12;
    const head=this.add(MeshBuilder.CreateSphere('hooded-head',{diameter:.78,segments:16},this.scene),0,2.02,.02,this.materials.mask);head.scaling.set(.83,1,.82);
    const face=this.add(MeshBuilder.CreateSphere('face-shadow',{diameter:.43,segments:12},this.scene),0,1.98,.31,this.materials.mask);face.scaling.set(.9,.76,.25);
    for(const x of [-.13,.13]){const eye=this.add(MeshBuilder.CreateSphere('ember-eye',{diameter:.055,segments:8},this.scene),x,2.02,.42,this.materials.eyes);eye.scaling.z=.42;}
    for(const side of [-1,1]){
      const shoulder=this.add(MeshBuilder.CreateSphere('shoulder-plate',{diameter:.46,segments:10},this.scene),side*.43,1.55,0,this.materials.gold);shoulder.scaling.set(1,.72,.9);
      const armPivot=new TransformNode('arm-pivot',this.scene);armPivot.parent=this.root;armPivot.position.set(side*.43,1.47,0);
      const arm=MeshBuilder.CreateCylinder('armored-arm',{height:.88,diameterTop:.2,diameterBottom:.27,tessellation:8},this.scene);arm.parent=armPivot;arm.position.y=-.42;arm.material=this.materials.armor;this.arms.push(armPivot);this.parts.push(arm);
    }
    for(const side of [-1,1]){
      const pivot=new TransformNode('leg-pivot',this.scene);pivot.parent=this.root;pivot.position.set(side*.2,.74,.02);
      const leg=MeshBuilder.CreateCylinder('traveler-leg',{height:.78,diameterTop:.22,diameterBottom:.29,tessellation:8},this.scene);leg.parent=pivot;leg.position.y=-.37;leg.material=this.materials.cloak;
      const boot=MeshBuilder.CreateBox('armored-boot',{width:.3,height:.19,depth:.48},this.scene);boot.parent=pivot;boot.position.set(0,-.72,.12);boot.material=this.materials.gold;
      this.legs.push(pivot);this.parts.push(leg,boot);
    }
    const cape=this.add(MeshBuilder.CreateBox('back-cloak',{width:.82,height:1.25,depth:.08},this.scene),0,1.1,-.42,this.materials.cloth);cape.rotation.x=-.12;
    for(const mesh of this.parts){mesh.isPickable=false;shadows.addShadowCaster(mesh,true);}
  }
  add(mesh,x,y,z,material){mesh.parent=this.root;mesh.position.set(x,y,z);mesh.material=material;this.parts.push(mesh);return mesh;}
  setPosition(x,z){this.root.position.set(x,0,z);this.root.rotation.y=Math.PI;this.velocity.set(0,0,0);this.verticalVelocity=0;this.grounded=true;}
  isBlocked(x,z){
    const b=this.bounds;if(x<b.minX||x>b.maxX||z<b.minZ||z>b.maxZ)return true;
    return this.colliders.some(c=>x+this.radius>c.minX&&x-this.radius<c.maxX&&z+this.radius>c.minZ&&z-this.radius<c.maxZ);
  }
  update(dt,controls){
    const len=Math.hypot(controls.x,controls.z),ix=len>1?controls.x/len:controls.x,iz=len>1?controls.z/len:controls.z;
    const blend=Math.min(1,dt*(len>.08?13:9));this.velocity.x+=(ix*this.moveSpeed-this.velocity.x)*blend;this.velocity.z+=(iz*this.moveSpeed-this.velocity.z)*blend;
    const nx=this.root.position.x+this.velocity.x*dt,nz=this.root.position.z+this.velocity.z*dt;
    if(!this.isBlocked(nx,this.root.position.z))this.root.position.x=nx;else this.velocity.x*=.12;
    if(!this.isBlocked(this.root.position.x,nz))this.root.position.z=nz;else this.velocity.z*=.12;
    if(controls.jump&&this.grounded){this.verticalVelocity=6.1;this.grounded=false;}
    if(!this.grounded){this.verticalVelocity-=17.5*dt;this.root.position.y+=this.verticalVelocity*dt;if(this.root.position.y<=0){this.root.position.y=0;this.verticalVelocity=0;this.grounded=true;}}
    const moving=Math.hypot(this.velocity.x,this.velocity.z)>.3;
    if(moving){
      this.walkPhase+=dt*8;const yaw=Math.atan2(this.velocity.x,this.velocity.z);let d=yaw-this.root.rotation.y;
      while(d>Math.PI)d-=Math.PI*2;while(d<-Math.PI)d+=Math.PI*2;this.root.rotation.y+=d*Math.min(1,dt*11);
    }
    const stride=moving?Math.sin(this.walkPhase)*.54:Math.sin(performance.now()*.0014)*.045;
    this.legs[0].rotation.x=stride;this.legs[1].rotation.x=-stride;this.arms[0].rotation.x=-stride*.74;this.arms[1].rotation.x=stride*.74;
    this.torso.position.y=1.25+(moving?Math.abs(Math.sin(this.walkPhase*2))*.035:0);
    return moving;
  }
  dispose(){this.root.dispose(false,true);}
}