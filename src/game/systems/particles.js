export function createParticleSystem(getSettings,cellCenter){
 const particles=[];
 function emit(x,y,color,count=12,power=1){
  const settings=getSettings();if(settings.reduced)return;
  const c=cellCenter(x,y),n=settings.performance?Math.ceil(count*.45):count;
  for(let i=0;i<n;i++){const angle=Math.random()*Math.PI*2,speed=(.25+Math.random()*1.8)*power,life=.5+Math.random()*.7;particles.push({x:c.x,y:c.y,vx:Math.cos(angle)*speed,vy:Math.sin(angle)*speed,life,max:life,size:1+Math.random()*2.8,color})}
  const cap=settings.performance?100:260;if(particles.length>cap)particles.splice(0,particles.length-cap);
 }
 function draw(ctx,dt){
  for(let i=particles.length-1;i>=0;i--){const p=particles[i];p.x+=p.vx*dt*.06;p.y+=p.vy*dt*.06;p.vx*=.992;p.vy*=.992;p.life-=dt/1000;if(p.life<=0){particles.splice(i,1);continue}ctx.globalAlpha=Math.max(0,p.life/p.max);ctx.fillStyle=p.color;ctx.shadowColor=p.color;ctx.shadowBlur=getSettings().performance?0:4;ctx.beginPath();ctx.arc(p.x,p.y,p.size,0,Math.PI*2);ctx.fill()}
  ctx.globalAlpha=1;ctx.shadowBlur=0;
 }
 return{emit,draw,clear:()=>{particles.length=0},count:()=>particles.length};
}
