import {Color3,MeshBuilder,PointLight,StandardMaterial,TransformNode,Vector3} from '@babylonjs/core';
function mat(scene,name,color,{specular='#303944',emissive=null,power=64}={}) {
  const m=new StandardMaterial(name,scene);
  m.diffuseColor=Color3.FromHexString(color);
  m.specularColor=Color3.FromHexString(specular);
  m.specularPower=power;
  if(emissive)m.emissiveColor=Color3.FromHexString(emissive);
  return m;
}
export class WorldBuilder {
  constructor(scene,shadows){this.scene=scene;this.shadowGenerator=shadows;this.colliders=[];this.baseColliders=[];this.dynamicRoot=null;this.sigils=[];this.dust=[];this.portal=null;this.portalLight=null;}
  build(){
    const s=this.scene;
    this.m={stone:mat(s,'basalt','#303744',{specular:'#697487',power:72}),dark:mat(s,'deep-basalt','#151d2a',{specular:'#394759'}),gold:mat(s,'old-gold','#9b7138',{specular:'#f0c77b',power:112}),glow:mat(s,'warm-runes','#f3c46d',{emissive:'#d18a37',specular:'#fff0c5',power:128}),blue:mat(s,'cold-crystal','#3a8caf',{emissive:'#164b73',specular:'#8fdfff',power:128}),portal:mat(s,'portal-energy','#4b9cc7',{emissive:'#246f9c',specular:'#b0ecff',power:128}),dust:mat(s,'dust-material','#a9c8d9',{emissive:'#7199b0'})};
    this.createGround();this.createArchitecture();this.createPortal();this.createDust();
    this.baseColliders=this.colliders.slice();
    return {colliders:this.colliders,portal:this.portal,setLevel:l=>this.setLevel(l),update:dt=>this.update(dt),setSigilState:(i,a)=>this.setSigilState(i,a),setPortalOpen:a=>this.setPortalOpen(a)};
  }
  createGround(){
    const ground=MeshBuilder.CreateGround('sanctuary-floor',{width:42,height:42,subdivisions:1},this.scene);
    ground.position.y=-.11;ground.material=this.m.dark;ground.receiveShadows=true;ground.isPickable=false;
    const lines=[];
    for(let i=-18;i<=18;i+=2){lines.push([new Vector3(i,-.095,-18),new Vector3(i,-.095,18)]);lines.push([new Vector3(-18,-.095,i),new Vector3(18,-.095,i)]);}
    const grid=MeshBuilder.CreateLineSystem('cut-stone-seams',{lines},this.scene);
    grid.color=new Color3(.15,.2,.27);grid.alpha=.32;grid.isPickable=false;
    for(const [name,diameter,thickness,color] of [['outer-inlay',30,.075,this.m.gold],['inner-inlay',13,.045,this.m.blue]]){
      const ring=MeshBuilder.CreateTorus(name,{diameter,thickness,tessellation:80},this.scene);ring.position.y=-.04;ring.material=color;ring.isPickable=false;
    }
    this.createBox('north-wall',0,3.4,-20.5,42,7,1.2,this.m.dark,true);
    this.createBox('south-wall',0,3.4,20.5,42,7,1.2,this.m.dark,true);
    this.createBox('west-wall',-20.5,3.4,0,1.2,7,42,this.m.dark,true);
    this.createBox('east-wall',20.5,3.4,0,1.2,7,42,this.m.dark,true);
    this.colliders.push({minX:-21.2,maxX:-19.4,minZ:-21,maxZ:21},{minX:19.4,maxX:21.2,minZ:-21,maxZ:21},{minX:-21,maxX:21,minZ:-21.2,maxZ:-19.6},{minX:-21,maxX:21,minZ:19.6,maxZ:21.2});
  }
  createArchitecture(){
    const corners=[[-14,-14],[14,-14],[-14,14],[14,14],[-14,-5],[14,-5],[-14,5],[14,5]];
    corners.forEach(([x,z],i)=>this.createPillar(x,z,i%3===0?8.5:6.7));
    for(let i=-1;i<=1;i++){const x=i*5.5;this.createPillar(x,-18.2,5.8,.9);this.createPillar(x,18.2,5.8,.9);}
    const fallen=MeshBuilder.CreateCylinder('fallen-column',{height:6.2,diameterTop:.68,diameterBottom:.94,tessellation:10},this.scene);
    fallen.position.set(-8.5,1,.5);fallen.rotation.z=.83;fallen.material=this.m.stone;fallen.receiveShadows=true;this.shadowGenerator.addShadowCaster(fallen);
    this.colliders.push({minX:-10.3,maxX:-6.9,minZ:-.1,maxZ:1.4});
    const cap=MeshBuilder.CreateBox('fallen-capital',{width:1.6,height:.38,depth:1.5},this.scene);
    cap.position.set(-10.8,.28,3.4);cap.rotation.y=.25;cap.material=this.m.stone;cap.receiveShadows=true;this.shadowGenerator.addShadowCaster(cap);
    this.createBox('altar-platform',0,.16,-11.8,9.4,.32,5.2,this.m.stone,true);
    this.createBox('altar-step',0,.34,-13.1,7.8,.34,2.6,this.m.dark,true);
    this.createPillar(-5.8,-11.5,4.8,1.05);this.createPillar(5.8,-11.5,4.8,1.05);
  }
  createPillar(x,z,height,width=.82){
    const shaft=MeshBuilder.CreateCylinder('ruin-column',{height,diameterTop:width*.78,diameterBottom:width,tessellation:10},this.scene);
    shaft.position.set(x,height/2,z);shaft.material=this.m.stone;shaft.receiveShadows=true;this.shadowGenerator.addShadowCaster(shaft);
    const capital=MeshBuilder.CreateBox('column-capital',{width:width*1.55,height:.42,depth:width*1.55},this.scene);
    capital.position.set(x,height-.1,z);capital.material=this.m.dark;capital.receiveShadows=true;this.shadowGenerator.addShadowCaster(capital);
    const base=MeshBuilder.CreateCylinder('column-base',{height:.42,diameter:width*1.55,tessellation:10},this.scene);
    base.position.set(x,.2,z);base.material=this.m.gold;this.shadowGenerator.addShadowCaster(base);
    this.colliders.push({minX:x-width*.7,maxX:x+width*.7,minZ:z-width*.7,maxZ:z+width*.7});
  }
  createPortal(){
    const ring=MeshBuilder.CreateTorus('ancient-gate-ring',{diameter:4.5,thickness:.28,tessellation:64},this.scene);
    ring.rotation.x=Math.PI/2;ring.position.set(0,2.6,-15.7);ring.material=this.m.portal;ring.isPickable=false;
    const inner=MeshBuilder.CreateTorus('gate-inner-rune',{diameter:3.65,thickness:.055,tessellation:64},this.scene);
    inner.rotation.x=Math.PI/2;inner.position.copyFrom(ring.position);inner.material=this.m.glow;inner.isPickable=false;
    const core=MeshBuilder.CreateSphere('gate-heart',{diameter:2.75,segments:24},this.scene);
    core.position.set(0,2.58,-15.72);core.scaling.x=.03;core.material=this.m.portal;core.isPickable=false;
    const left=MeshBuilder.CreateBox('gate-pier-left',{width:.8,height:5.4,depth:.9},this.scene);
    left.position.set(-2.65,2.7,-15.7);left.material=this.m.dark;left.receiveShadows=true;this.shadowGenerator.addShadowCaster(left);
    const right=left.clone('gate-pier-right');right.position.x=2.65;this.shadowGenerator.addShadowCaster(right);
    this.portal={ring,inner,core,left,right,position:new Vector3(0,0,-15.7)};
    this.portalLight=new PointLight('gate-aura',new Vector3(0,3,-14.7),this.scene);
    this.portalLight.diffuse=new Color3(.22,.57,.86);this.portalLight.intensity=.35;this.portalLight.range=12;
  }
  setLevel(level){
    if(this.dynamicRoot)this.dynamicRoot.dispose(false,false);
    this.colliders.splice(0,this.colliders.length,...this.baseColliders);
    this.dynamicRoot=new TransformNode('level-props-root',this.scene);
    this.sigils=level.sigils.map((point,index)=>this.createSigil(point,index));
    this.portal.position.set(level.exit.x,0,level.exit.z);
    this.portal.ring.position.set(level.exit.x,2.6,level.exit.z);
    this.portal.inner.position.copyFrom(this.portal.ring.position);
    this.portal.core.position.set(level.exit.x,2.58,level.exit.z-.02);
    this.portal.left.position.set(level.exit.x-2.65,2.7,level.exit.z);
    this.portal.right.position.set(level.exit.x+2.65,2.7,level.exit.z);
    this.portalLight.position.set(level.exit.x,3,level.exit.z+1);
    this.portalLight.intensity=.25;
    for(const o of level.obstacles||[]){
      const mesh=this.createBox('chapter-obstruction',o.x,o.height/2,o.z,o.width,o.height,o.depth,this.m.stone,false,this.dynamicRoot);
      mesh.receiveShadows=true;
      this.colliders.push({minX:o.x-o.width/2,maxX:o.x+o.width/2,minZ:o.z-o.depth/2,maxZ:o.z+o.depth/2});
    }
  }
  createSigil(point,index){
    const s=this.scene;
    const pedestal=MeshBuilder.CreateCylinder('sigil-plinth',{height:.38,diameter:1.55,tessellation:8},s);
    pedestal.position.set(point.x,.19,point.z);pedestal.material=this.m.dark;pedestal.parent=this.dynamicRoot;pedestal.receiveShadows=true;
    const ring=MeshBuilder.CreateTorus('sigil-ring',{diameter:1.28,thickness:.075,tessellation:40},s);
    ring.position.set(point.x,.42,point.z);ring.material=this.m.blue;ring.parent=this.dynamicRoot;
    const rune=MeshBuilder.CreateCylinder('sigil-core',{height:.16,diameter:.64,tessellation:6},s);
    rune.position.set(point.x,.45,point.z);rune.material=this.m.blue;rune.parent=this.dynamicRoot;
    const shard=MeshBuilder.CreateSphere('sigil-shard',{diameter:.42,segments:12},s);
    shard.position.set(point.x,1.12,point.z);shard.scaling.y=1.45;shard.rotation.y=index*.7;shard.material=this.m.blue;shard.parent=this.dynamicRoot;
    return {point,ring,rune,shard,active:false};
  }
  setSigilState(index,active){
    const s=this.sigils[index];if(!s||s.active===active)return;s.active=active;
    s.ring.material=active?this.m.glow:this.m.blue;s.rune.material=active?this.m.glow:this.m.blue;s.shard.material=active?this.m.glow:this.m.blue;
  }
  setPortalOpen(open){
    this.portal.core.scaling.x=open?1:.03;this.portal.core.material=open?this.m.portal:this.m.dark;
    this.portal.ring.material=open?this.m.glow:this.m.portal;this.portal.inner.material=open?this.m.glow:this.m.blue;
    this.portalLight.intensity=open?2.6:.25;
  }
  createDust(){
    for(let i=0;i<34;i++){
      const mote=MeshBuilder.CreateSphere('ambient-mote',{diameter:.035+Math.random()*.055,segments:4},this.scene);
      mote.material=this.m.dust;mote.position.set((Math.random()-.5)*30,.6+Math.random()*6,(Math.random()-.5)*30);mote.isPickable=false;
      this.dust.push({mesh:mote,phase:Math.random()*Math.PI*2,speed:.2+Math.random()*.5});
    }
  }
  createBox(name,x,y,z,width,height,depth,mat,cast=false,parent=null){
    const box=MeshBuilder.CreateBox(name,{width,height,depth},this.scene);
    box.position.set(x,y,z);box.material=mat;if(parent)box.parent=parent;
    if(cast){box.receiveShadows=true;this.shadowGenerator.addShadowCaster(box);}
    return box;
  }
  update(dt){
    const t=performance.now()*.001;
    for(const item of this.dust){item.mesh.position.y+=Math.sin(t*item.speed+item.phase)*dt*.16;item.mesh.position.x+=Math.cos(t*.18+item.phase)*dt*.035;}
    this.sigils.forEach((s,i)=>{s.shard.rotation.y+=dt*(s.active?.9:.45);s.shard.position.y=1.1+Math.sin(t*1.4+i)*.12;});
    if(this.portal?.ring){this.portal.ring.rotation.z=Math.sin(t*.25)*.035;this.portal.inner.rotation.z-=dt*.12;}
  }
}