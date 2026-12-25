import { getShadowPos } from './raycast.js';
export function solveLevel(level,shadowOffsets){
 const walls=new Set(level.walls.map(p=>p.x+','+p.y)),doors=new Set(level.doors.map(p=>p.x+','+p.y));
 const buttonBits=new Map(level.buttons.map((p,i)=>[p.x+','+p.y,i])),full=(1<<level.buttons.length)-1;
 const press=(x,y,d,mask)=>{const p=getShadowPos({x,y},d,level,shadowOffsets);if(p){const i=buttonBits.get(p.x+','+p.y);if(i!==undefined)mask|=1<<i}return mask};
 const start=[level.start.x,level.start.y,0,0];start[3]=press(start[0],start[1],0,0);
 const key=s=>s.join(','),queue=[{s:start,depth:0}],seen=new Set([key(start)]);let head=0;
 while(head<queue.length&&seen.size<200000){
  const {s,depth}=queue[head++],[x,y,d,mask]=s;
  if(x===level.goal.x&&y===level.goal.y&&mask===full)return{solvable:true,minMoves:depth,visited:seen.size};
  for(const a of [[0,-1],[0,1],[-1,0],[1,0],['turn',-1],['turn',1]]){
   let nx=x,ny=y,nd=d;
   if(a[0]==='turn')nd=(d+a[1]+4)%4;
   else{nx+=a[0];ny+=a[1];if(nx<0||ny<0||nx>=level.width||ny>=level.height||walls.has(nx+','+ny)||(mask!==full&&doors.has(nx+','+ny)))continue}
   const nm=press(nx,ny,nd,mask),next=[nx,ny,nd,nm],k=key(next);
   if(!seen.has(k)){seen.add(k);queue.push({s:next,depth:depth+1})}
  }
 }
 return{solvable:false,minMoves:null,visited:seen.size};
}
export function validateLevels(levels,shadowOffsets){return levels.map(level=>({id:level.id,name:level.name,...solveLevel(level,shadowOffsets)}))}
