export function createRenderer(runtime){
 const {canvas,sceneCanvas,view,state,settings,camera,ambient}=runtime;
 let ctx=canvas.getContext('2d',{alpha:true});
 const sceneCtx=sceneCanvas.getContext('2d');
 const {currentLevel,allButtonsPressed,getShadowPos,getShadowTrace,cellCenter,drawParticles,getAnim,completeAnimation,getDoorOpenAt}=runtime;
 let staticDirty=true,lastFrame=0,frameTime=0;
 function rebuildStaticScene(){
 if(!view.w||!view.h)return;sceneCtx.setTransform(view.dpr,0,0,view.dpr);
 const previous=ctx;ctx=sceneCtx;
 try{ctx.clearRect(0,0,view.w,view.h);drawArchitecture();const l=currentLevel();for(let y=0;y<l.height;y++)for(let x=0;x<l.width;x++)drawFloor(l,x,y);l.walls.forEach(p=>drawWall(p.x,p.y));(l.mirrors||[]).forEach(m=>drawMirror(m,0));(l.lenses||[]).forEach(p=>drawLens(p,0))}
 finally{ctx=previous}
 staticDirty=false;
}
function resize(){
 ambient.length=0;
 const rect=canvas.getBoundingClientRect();view.w=rect.width;view.h=rect.height;view.dpr=Math.min(window.devicePixelRatio||1,settings.performance?1.25:2);
 canvas.width=Math.round(rect.width*view.dpr);canvas.height=Math.round(rect.height*view.dpr);ctx.setTransform(view.dpr,0,0,view.dpr,0,0);
 sceneCanvas.width=canvas.width;sceneCanvas.height=canvas.height;sceneCtx.setTransform(view.dpr,0,0,view.dpr,0,0);staticDirty=true;
 for(let i=0;i<45;i++)ambient.push({x:Math.random()*view.w,y:Math.random()*view.h,r:.5+Math.random()*1.5,vx:(Math.random()-.5)*.12,vy:-.08-Math.random()*.18,a:.12+Math.random()*.35});
}

 function roundedRect(c,x,y,w,h,r){c.beginPath();c.roundRect?c.roundRect(x,y,w,h,r):(c.rect(x,y,w,h))}
function drawAmbient(dt){
 const g=ctx.createRadialGradient(view.w*.5,view.h*.48,10,view.w*.5,view.h*.48,Math.max(view.w,view.h)*.7);g.addColorStop(0,'rgba(24,47,67,.32)');g.addColorStop(.55,'rgba(8,16,26,.1)');g.addColorStop(1,'rgba(3,7,12,.72)');ctx.fillStyle=g;ctx.fillRect(0,0,view.w,view.h);
 for(const p of ambient){p.x+=p.vx*dt;p.y+=p.vy*dt;if(p.y<-5){p.y=view.h+5;p.x=Math.random()*view.w}if(p.x<0)p.x=view.w;if(p.x>view.w)p.x=0;ctx.globalAlpha=p.a;ctx.fillStyle='#a9c8d9';ctx.beginPath();ctx.arc(p.x,p.y,p.r,0,Math.PI*2);ctx.fill()}ctx.globalAlpha=1;
}
function drawArchitecture(){
 const {boardX:x,boardY:y,boardW:w,boardH:h}=view;
 ctx.save();
 const frame=ctx.createLinearGradient(x-22,y-22,x+w+22,y+h+22);frame.addColorStop(0,'rgba(120,145,170,.12)');frame.addColorStop(.5,'rgba(28,43,58,.38)');frame.addColorStop(1,'rgba(120,145,170,.08)');
 ctx.lineWidth=1;ctx.strokeStyle=frame;roundedRect(ctx,x-18,y-18,w+36,h+36,15);ctx.stroke();
 ctx.strokeStyle='rgba(197,161,91,.24)';ctx.lineWidth=1;
 const corners=[[x-14,y-14,1,1],[x+w+14,y-14,-1,1],[x-14,y+h+14,1,-1],[x+w+14,y+h+14,-1,-1]];
 corners.forEach(([cx,cy,sx,sy])=>{ctx.beginPath();ctx.moveTo(cx,cy+sy*16);ctx.lineTo(cx,cy);ctx.lineTo(cx+sx*16,cy);ctx.stroke();ctx.beginPath();ctx.arc(cx,cy,2,0,Math.PI*2);ctx.fillStyle='#c79a4c';ctx.fill()});
 // الأعمدة والزخارف خارج شبكة اللعب
 const colW=Math.min(16,view.cell*.24),colH=Math.min(48,view.cell*.75);
 [[x-10,y+view.cell*.35],[x+w+10,y+view.cell*.35],[x-10,y+h-view.cell*.7],[x+w+10,y+h-view.cell*.7]].forEach(([cx,cy])=>{
  const gg=ctx.createLinearGradient(cx-colW/2,cy,cx+colW/2,cy);gg.addColorStop(0,'#1a2633');gg.addColorStop(.45,'#354456');gg.addColorStop(1,'#111a25');
  ctx.fillStyle=gg;ctx.fillRect(cx-colW/2,cy,colW,colH);ctx.fillStyle='rgba(205,177,118,.23)';ctx.fillRect(cx-colW/2,cy,colW,2);ctx.fillRect(cx-colW/2,cy+colH-2,colW,2);
 });
 ctx.restore();
}
function drawFloor(l,x,y){
 const s=view.cell,seed=(x*17+y*29+l.id*13)%7;
 const px=view.boardX+x*s,py=view.boardY+y*s;
 const g=ctx.createLinearGradient(px,py,px+s,py+s);g.addColorStop(0,seed===0?'#1b2835':'#17222e');g.addColorStop(.55,'#111b26');g.addColorStop(1,'#0d151e');
 ctx.fillStyle=g;ctx.fillRect(px,py,s,s);
 ctx.strokeStyle='rgba(135,164,188,.11)';ctx.lineWidth=1;ctx.strokeRect(px+.5,py+.5,s-1,s-1);
 ctx.strokeStyle='rgba(171,190,204,.07)';ctx.beginPath();ctx.moveTo(px+s*.16,py+s*.22);ctx.lineTo(px+s*.31,py+s*.17);ctx.moveTo(px+s*.7,py+s*.76);ctx.lineTo(px+s*.82,py+s*.7);ctx.stroke();
 if(seed===2||seed===5){ctx.strokeStyle='rgba(197,166,110,.09)';ctx.beginPath();ctx.arc(px+s*.5,py+s*.5,s*.28,0,Math.PI*2);ctx.stroke();ctx.beginPath();ctx.arc(px+s*.5,py+s*.5,s*.19,0,Math.PI*2);ctx.stroke()}
 const shade=ctx.createLinearGradient(px,py,px,py+s);shade.addColorStop(0,'rgba(0,0,0,.03)');shade.addColorStop(1,'rgba(0,0,0,.23)');ctx.fillStyle=shade;ctx.fillRect(px,py,s,s);
}
function drawWall(x,y){
 const s=view.cell,p=cellCenter(x,y),w=s*.88,h=s*.82,xx=p.x-w/2,yy=p.y-h/2+1,depth=s*.11;
 ctx.save();ctx.shadowColor='rgba(0,0,0,.55)';ctx.shadowBlur=s*.17;ctx.shadowOffsetY=depth*.6;
 ctx.fillStyle='#0a111a';ctx.fillRect(xx,yy+depth,w,h);
 ctx.shadowBlur=0;ctx.shadowOffsetY=0;
 const side=ctx.createLinearGradient(xx,yy,xx+w,yy+h);side.addColorStop(0,'#536174');side.addColorStop(.25,'#354457');side.addColorStop(1,'#202c3a');
 ctx.fillStyle=side;ctx.beginPath();ctx.moveTo(xx,yy);ctx.lineTo(xx+w,yy);ctx.lineTo(xx+w,yy+h);ctx.lineTo(xx,yy+h);ctx.closePath();ctx.fill();
 ctx.fillStyle='rgba(130,151,174,.4)';ctx.fillRect(xx+2,yy+2,w-4,2);
 ctx.fillStyle='rgba(0,0,0,.25)';ctx.fillRect(xx+2,yy+h-4,w-4,3);
 ctx.strokeStyle='rgba(194,208,221,.16)';ctx.strokeRect(xx+.5,yy+.5,w-1,h-1);
 ctx.strokeStyle='rgba(8,14,22,.42)';ctx.beginPath();ctx.moveTo(xx+w*.55,yy+3);ctx.lineTo(xx+w*.48,yy+h*.48);ctx.lineTo(xx+w*.68,yy+h-3);ctx.stroke();
 ctx.restore();
}
function drawBlocker(x,y,time){
 const s=view.cell,p=cellCenter(x,y),r=s*.34,phase=Math.sin(time*.002+x+y)*.045;
 ctx.save();ctx.translate(p.x,p.y);ctx.rotate(Math.PI/4);
 ctx.shadowColor='rgba(139,87,244,.7)';ctx.shadowBlur=s*.28;
 const g=ctx.createLinearGradient(-r,-r,r,r);g.addColorStop(0,'#e4caff');g.addColorStop(.25,'#9b70f0');g.addColorStop(.62,'#6035bd');g.addColorStop(1,'#25154f');
 ctx.fillStyle=g;ctx.globalAlpha=.9;ctx.beginPath();ctx.moveTo(0,-r*(1+phase));ctx.lineTo(r*.72,-r*.35);ctx.lineTo(r*.55,r*.72);ctx.lineTo(-r*.55,r*.72);ctx.lineTo(-r*.72,-r*.35);ctx.closePath();ctx.fill();
 ctx.globalAlpha=.65;ctx.strokeStyle='#e2c8ff';ctx.lineWidth=1;ctx.stroke();
 ctx.globalAlpha=.45;ctx.beginPath();ctx.moveTo(0,-r*.8);ctx.lineTo(0,r*.6);ctx.moveTo(-r*.5,-r*.25);ctx.lineTo(r*.35,r*.35);ctx.stroke();
 ctx.restore();
}
function drawMirror(m,time){
 const s=view.cell,p=cellCenter(m.x,m.y),r=s*.31;ctx.save();ctx.translate(p.x,p.y);ctx.rotate(Math.PI/4);
 const g=ctx.createLinearGradient(-r,-r,r,r);g.addColorStop(0,'rgba(235,250,255,.78)');g.addColorStop(.22,'rgba(94,172,218,.48)');g.addColorStop(.52,'rgba(27,72,105,.78)');g.addColorStop(1,'rgba(8,22,39,.92)');
 ctx.shadowColor='rgba(116,207,255,.42)';ctx.shadowBlur=settings.performance?2:s*.16;ctx.fillStyle=g;ctx.beginPath();ctx.moveTo(0,-r);ctx.lineTo(r*.72,0);ctx.lineTo(0,r);ctx.lineTo(-r*.72,0);ctx.closePath();ctx.fill();ctx.shadowBlur=0;ctx.strokeStyle='rgba(220,247,255,.86)';ctx.lineWidth=1.2;ctx.stroke();
 ctx.rotate(-Math.PI/4);ctx.strokeStyle='rgba(255,255,255,.9)';ctx.lineWidth=2;ctx.beginPath();if(m.face==='slash'){ctx.moveTo(-r*.52,r*.45);ctx.lineTo(r*.52,-r*.45)}else{ctx.moveTo(-r*.52,-r*.45);ctx.lineTo(r*.52,r*.45)}ctx.stroke();ctx.globalAlpha=.36+.12*Math.sin(time*.003+m.x);ctx.fillStyle='#d7f6ff';ctx.beginPath();ctx.arc(-r*.25,-r*.22,Math.max(1.2,r*.1),0,Math.PI*2);ctx.fill();ctx.restore();
}
function drawLens(l,time){
 const s=view.cell,p=cellCenter(l.x,l.y),r=s*.27;ctx.save();ctx.translate(p.x,p.y);ctx.shadowColor='rgba(81,190,255,.56)';ctx.shadowBlur=settings.performance?2:s*.16;
 const g=ctx.createRadialGradient(-r*.35,-r*.38,1,0,0,r*1.2);g.addColorStop(0,'rgba(231,251,255,.92)');g.addColorStop(.35,'rgba(117,205,255,.55)');g.addColorStop(1,'rgba(27,93,151,.2)');ctx.fillStyle=g;ctx.beginPath();ctx.arc(0,0,r,0,Math.PI*2);ctx.fill();ctx.shadowBlur=0;
 ctx.strokeStyle='rgba(183,235,255,.9)';ctx.lineWidth=1.5;ctx.beginPath();ctx.arc(0,0,r*.9,0,Math.PI*2);ctx.stroke();ctx.globalAlpha=.7;ctx.strokeStyle='rgba(218,247,255,.8)';ctx.beginPath();ctx.ellipse(0,0,r*1.2,r*.42,time*.0006,0,Math.PI*2);ctx.stroke();ctx.restore();
}
function drawButton(b,pressed,time){
 const s=view.cell,p=cellCenter(b.x,b.y),r=s*.29;
 ctx.save();ctx.translate(p.x,p.y);
 ctx.fillStyle='rgba(0,0,0,.42)';ctx.beginPath();ctx.ellipse(0,s*.17,r*1.25,r*.48,0,0,Math.PI*2);ctx.fill();
 const color=pressed?'#25d6a0':'#ed626d';
 ctx.shadowColor=pressed?'rgba(37,214,160,.6)':'rgba(240,85,96,.5)';ctx.shadowBlur=s*(pressed?.24:.16);
 ctx.fillStyle=pressed?'#174b46':'#552a34';ctx.beginPath();ctx.arc(0,0,r*1.05,0,Math.PI*2);ctx.fill();
 ctx.shadowBlur=0;ctx.strokeStyle=color;ctx.lineWidth=s*.045;ctx.beginPath();ctx.arc(0,0,r*.82,0,Math.PI*2);ctx.stroke();
 ctx.fillStyle=pressed?'#9effd8':'#ffadb0';ctx.globalAlpha=.95;ctx.beginPath();ctx.arc(0,0,r*.43,0,Math.PI*2);ctx.fill();
 ctx.globalAlpha=.7;ctx.strokeStyle=pressed?'#d7fff1':'#ffd0d2';ctx.lineWidth=1;ctx.beginPath();ctx.moveTo(-r*.22,0);ctx.lineTo(r*.22,0);ctx.moveTo(0,-r*.22);ctx.lineTo(0,r*.22);ctx.stroke();
 if(!pressed){ctx.globalAlpha=.3+.12*Math.sin(time*.004);ctx.strokeStyle=color;ctx.lineWidth=1;ctx.beginPath();ctx.arc(0,0,r*(1.25+.06*Math.sin(time*.003)),0,Math.PI*2);ctx.stroke()}
 ctx.restore();
}
function drawDoor(d,open,time){
 const s=view.cell,p=cellCenter(d.x,d.y),w=s*.68,h=s*.82;
 ctx.save();ctx.translate(p.x,p.y);
 if(open){
  const t=Math.max(0,Math.min(1,(time-getDoorOpenAt())/520)),ease=1-Math.pow(1-t,3);ctx.globalAlpha=.22+.18*ease;ctx.strokeStyle='#39e5b0';ctx.lineWidth=2;ctx.shadowColor='#25d6a0';ctx.shadowBlur=s*.25;ctx.beginPath();ctx.arc(0,0,s*(.25+.12*ease),0,Math.PI*2);ctx.stroke();
  ctx.globalAlpha=.1*(1-ease);ctx.fillStyle='#25d6a0';ctx.beginPath();ctx.arc(0,0,s*.3,0,Math.PI*2);ctx.fill();
  ctx.globalAlpha=.68*(1-ease);ctx.fillStyle='#1d7a68';ctx.fillRect(-w/2-ease*s*.35,-h/2,w*.28,h);ctx.fillRect(w/2+ease*s*.07,-h/2,w*.28,h);
 }else{
  ctx.shadowColor='rgba(37,214,160,.45)';ctx.shadowBlur=s*.2;
  const g=ctx.createLinearGradient(-w/2,0,w/2,0);g.addColorStop(0,'#123f3b');g.addColorStop(.5,'#1d7a68');g.addColorStop(1,'#103b39');
  ctx.fillStyle=g;roundedRect(ctx,-w/2,-h/2,w,h,5);ctx.fill();ctx.shadowBlur=0;
  ctx.strokeStyle='rgba(139,255,218,.8)';ctx.lineWidth=1.2;ctx.stroke();
  ctx.strokeStyle='rgba(179,255,228,.45)';ctx.beginPath();ctx.moveTo(-w*.28,-h*.31);ctx.lineTo(-w*.28,h*.31);ctx.moveTo(w*.28,-h*.31);ctx.lineTo(w*.28,h*.31);ctx.stroke();
  ctx.globalAlpha=.5+.15*Math.sin(time*.003);ctx.fillStyle='#b6ffe8';ctx.beginPath();ctx.arc(0,0,2.5,0,Math.PI*2);ctx.fill();
 }
 ctx.restore();
}
function drawGoal(x,y,time){
 const s=view.cell,p=cellCenter(x,y),pulse=1+Math.sin(time*.002)*.055,r=s*.31*pulse;
 ctx.save();ctx.translate(p.x,p.y);
 const halo=ctx.createRadialGradient(0,0,1,0,0,s*.7);halo.addColorStop(0,'rgba(231,248,255,.22)');halo.addColorStop(.5,'rgba(140,232,255,.09)');halo.addColorStop(1,'rgba(140,232,255,0)');
 ctx.fillStyle=halo;ctx.beginPath();ctx.arc(0,0,s*.7,0,Math.PI*2);ctx.fill();
 ctx.shadowColor='rgba(225,247,255,.8)';ctx.shadowBlur=s*.25;ctx.strokeStyle='#dff7ff';ctx.lineWidth=2;ctx.beginPath();ctx.arc(0,0,r,0,Math.PI*2);ctx.stroke();ctx.shadowBlur=0;
 ctx.strokeStyle='rgba(140,232,255,.78)';ctx.lineWidth=1;ctx.beginPath();ctx.arc(0,0,r*.68,-Math.PI*.8,Math.PI*.85);ctx.stroke();
 ctx.fillStyle='rgba(238,251,255,.95)';ctx.shadowColor='#c5f3ff';ctx.shadowBlur=s*.2;ctx.beginPath();ctx.arc(0,0,s*.095,0,Math.PI*2);ctx.fill();
 ctx.restore();
}
function actorPosition(base,which,time,anim=getAnim()){
 if(!anim)return base;
 const t=Math.min(1,(time-anim.start)/anim.duration),e=1-Math.pow(1-t,3);
 const from=which==='char'?anim.fromChar:anim.fromShadow,to=which==='char'?anim.toChar:anim.toShadow;
 if(!from&&!to)return null;if(!from)return to;if(!to)return t<.75?from:null;
 return{x:from.x+(to.x-from.x)*e,y:from.y+(to.y-from.y)*e};
}
function drawBlockedPath(char,time){
 if(!char)return;const trace=getShadowTrace();if(trace.pos||!trace.blocked)return;
 const s=view.cell,a=cellCenter(char.x,char.y),hit=trace.blocked,b=cellCenter(hit.x,hit.y);
 ctx.save();ctx.strokeStyle=hit.type==='blocker'?'rgba(180,125,255,.8)':'rgba(126,190,232,.48)';ctx.lineWidth=2;ctx.setLineDash([s*.08,s*.11]);ctx.beginPath();ctx.moveTo(a.x,a.y);trace.path.forEach(p=>{const c=cellCenter(p.x,p.y);ctx.lineTo(c.x,c.y)});ctx.lineTo(b.x,b.y);ctx.stroke();ctx.setLineDash([]);
 ctx.globalAlpha=.72+.18*Math.sin(time*.008);ctx.strokeStyle=hit.type==='blocker'?'#bd94ff':'#94c9e8';ctx.lineWidth=1.6;ctx.beginPath();ctx.arc(b.x,b.y,s*.2,0,Math.PI*2);ctx.stroke();ctx.beginPath();ctx.moveTo(b.x-s*.07,b.y-s*.07);ctx.lineTo(b.x+s*.07,b.y+s*.07);ctx.moveTo(b.x+s*.07,b.y-s*.07);ctx.lineTo(b.x-s*.07,b.y+s*.07);ctx.stroke();ctx.restore();
}
function drawShadow(pos,time){
 if(!pos)return;const s=view.cell,p=cellCenter(pos.x,pos.y),r=s*.28,pulse=1+Math.sin(time*.003)*.035;
 ctx.save();ctx.translate(p.x,p.y);
 const halo=ctx.createRadialGradient(0,0,1,0,0,s*.53);halo.addColorStop(0,'rgba(74,170,255,.3)');halo.addColorStop(1,'rgba(74,170,255,0)');ctx.fillStyle=halo;ctx.beginPath();ctx.arc(0,0,s*.53,0,Math.PI*2);ctx.fill();
 ctx.globalAlpha=.55;ctx.fillStyle='#429ff2';ctx.beginPath();ctx.ellipse(0,s*.13,r*1.1,r*.48,0,0,Math.PI*2);ctx.fill();
 ctx.globalAlpha=.75;ctx.shadowColor='#54bcff';ctx.shadowBlur=s*.22;
 const g=ctx.createRadialGradient(-r*.35,-r*.4,1,0,0,r*1.2);g.addColorStop(0,'rgba(220,248,255,.9)');g.addColorStop(.3,'rgba(95,184,255,.68)');g.addColorStop(1,'rgba(31,107,211,.34)');
 ctx.fillStyle=g;ctx.beginPath();ctx.arc(0,0,r*pulse,0,Math.PI*2);ctx.fill();
 ctx.shadowBlur=0;ctx.strokeStyle='rgba(177,233,255,.9)';ctx.lineWidth=1.2;ctx.beginPath();ctx.arc(0,0,r*.96,0,Math.PI*2);ctx.stroke();
 ctx.globalAlpha=.7;ctx.strokeStyle='rgba(140,232,255,.7)';ctx.beginPath();ctx.ellipse(0,0,r*1.35,r*.46,time*.0005,0,Math.PI*2);ctx.stroke();
 ctx.restore();
}
function drawCharacter(pos,time){
 if(!pos)return;const s=view.cell,p=cellCenter(pos.x,pos.y),r=s*.29,breath=settings.reduced?1:1+Math.sin(time*.0032)*.025;
 ctx.save();ctx.translate(p.x,p.y);const animation=getAnim();if(animation&&animation.kind==='move'&&!settings.reduced){const t=Math.max(0,Math.min(1,(time-animation.start)/animation.duration)),squash=Math.sin(Math.PI*t)*.065;ctx.scale(1+squash,1-squash*.72)}
 ctx.fillStyle='rgba(0,0,0,.36)';ctx.beginPath();ctx.ellipse(0,s*.17,r*1.18,r*.48,0,0,Math.PI*2);ctx.fill();
 const aura=ctx.createRadialGradient(0,0,r*.2,0,0,s*.57);aura.addColorStop(0,'rgba(245,185,66,.26)');aura.addColorStop(1,'rgba(245,185,66,0)');ctx.fillStyle=aura;ctx.beginPath();ctx.arc(0,0,s*.57,0,Math.PI*2);ctx.fill();
 ctx.rotate(time*.00022);ctx.strokeStyle='rgba(255,220,144,.7)';ctx.lineWidth=1;ctx.beginPath();ctx.ellipse(0,0,r*1.35,r*.55,.18,0,Math.PI*2);ctx.stroke();ctx.rotate(-time*.00047);
 ctx.shadowColor='rgba(255,185,66,.9)';ctx.shadowBlur=s*.28;
 const g=ctx.createRadialGradient(-r*.36,-r*.38,1,0,0,r*1.3);g.addColorStop(0,'#fff8d9');g.addColorStop(.28,'#ffe5a3');g.addColorStop(.64,'#f5b942');g.addColorStop(1,'#a85c19');
 ctx.fillStyle=g;ctx.beginPath();ctx.arc(0,0,r*breath,0,Math.PI*2);ctx.fill();ctx.shadowBlur=0;
 ctx.strokeStyle='rgba(255,244,207,.85)';ctx.lineWidth=1;ctx.beginPath();ctx.arc(0,0,r*.98,0,Math.PI*2);ctx.stroke();
 // مؤشر مصدر الضوء يوضح الاتجاه الحالي
 const d=DIRS[state.lightDir],lx=d.x*s*.43,ly=d.y*s*.43;
 ctx.shadowColor='#ffe4a0';ctx.shadowBlur=s*.18;ctx.fillStyle='#fff0c1';ctx.beginPath();ctx.arc(lx,ly,Math.max(2,s*.045),0,Math.PI*2);ctx.fill();
 ctx.restore();
}
function drawLink(char,shadow,time){
 if(!char||!shadow)return;const trace=getShadowTrace(),points=[cellCenter(char.x,char.y),...trace.path.map(p=>cellCenter(p.x,p.y))];if(points.length<2)return;
 ctx.save();ctx.lineCap='round';ctx.lineJoin='round';ctx.shadowColor='rgba(102,190,255,.55)';ctx.shadowBlur=settings.performance?2:9;
 for(let i=1;i<points.length;i++){const a=points[i-1],b=points[i],g=ctx.createLinearGradient(a.x,a.y,b.x,b.y);g.addColorStop(0,'rgba(245,185,66,.52)');g.addColorStop(1,'rgba(112,190,255,.68)');ctx.strokeStyle=g;ctx.lineWidth=Math.max(1.5,view.cell*.038);ctx.beginPath();ctx.moveTo(a.x,a.y);ctx.lineTo(b.x,b.y);ctx.stroke();if(trace.path[i-1]&&trace.path[i-1].mirror){ctx.shadowBlur=0;ctx.strokeStyle='rgba(221,246,255,.92)';ctx.lineWidth=1.4;ctx.beginPath();ctx.arc(b.x,b.y,view.cell*.16,0,Math.PI*2);ctx.stroke();ctx.shadowBlur=settings.performance?2:9}}
 ctx.shadowBlur=0;ctx.restore();
}
function render(time){
 if(!view.w||!view.h)resize();
 const dt=Math.min(40,time-lastFrame||16);lastFrame=time;frameTime=time;
 const l=currentLevel(),pad=view.w<620?42:96,maxCell=Math.min(76,view.w<620?56:66);
 const cell=Math.max(23,Math.min(maxCell,(view.w-pad*2)/l.width,(view.h-(view.w<620?180:150))/l.height));
 view.cell=cell;view.boardW=cell*l.width;view.boardH=cell*l.height;view.boardX=(view.w-view.boardW)/2;view.boardY=(view.h-view.boardH)/2+(view.w<620?-10:0);
 if(staticDirty)rebuildStaticScene();
 ctx.clearRect(0,0,view.w,view.h);drawAmbient(dt);
 camera.scale+=(camera.target-camera.scale)*(1-Math.exp(-dt*.009));
 ctx.save();ctx.translate(view.w/2,view.h/2);ctx.scale(camera.scale,camera.scale);ctx.translate(-view.w/2,-view.h/2);
 if(camera.shake>0&&!settings.reduced){const amp=camera.shake;ctx.translate(Math.sin(time*.045+camera.shakePhase)*amp,Math.cos(time*.037+camera.shakePhase)*amp*.62);camera.shake*=Math.exp(-dt*.014);if(camera.shake<.08)camera.shake=0}
 ctx.drawImage(sceneCanvas,0,0,sceneCanvas.width,sceneCanvas.height,0,0,view.w,view.h);
 l.blockers.forEach(p=>drawBlocker(p.x,p.y,time));l.buttons.forEach(b=>drawButton(b,state.pressedButtons.has(b.id),time));
 const open=allButtonsPressed();l.doors.forEach(d=>drawDoor(d,open,time));drawGoal(l.goal.x,l.goal.y,time);
 const activeAnim=getAnim();if(activeAnim&&time-activeAnim.start>=activeAnim.duration)completeAnimation(time);
 const currentAnim=getAnim(),cpos=actorPosition(state.charPos,'char',time,currentAnim),spos=currentAnim?actorPosition(getShadowPos(),'shadow',time,currentAnim):getShadowPos();
 if(!spos)drawBlockedPath(cpos,time);else drawLink(cpos,spos,time);drawShadow(spos,time);drawCharacter(cpos,time);drawParticles(ctx,dt);
 ctx.restore();requestAnimationFrame(render);
}

 return {resize,start(){requestAnimationFrame(render)},markDirty(){staticDirty=true}};
}
