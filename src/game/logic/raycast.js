export function getShadowTrace(pos,dir,level,shadowOffsets){
 let dx=shadowOffsets[dir].x/2,dy=shadowOffsets[dir].y/2,x=pos.x,y=pos.y;
 let steps=level.rayLength||2,extended=false,reflections=0;const path=[];
 const inside=(cx,cy)=>cx>=0&&cy>=0&&cx<level.width&&cy<level.height;
 for(let i=0;i<steps;i++){
  x+=dx;y+=dy;
  if(!inside(x,y))return{pos:null,path,blocked:{x,y,type:'edge'},reflections};
  if((level.blockers||[]).some(p=>p.x===x&&p.y===y))return{pos:null,path,blocked:{x,y,type:'blocker'},reflections};
  const segment={x,y,mirror:null,lens:false};path.push(segment);
  if(!extended&&(level.lenses||[]).some(p=>p.x===x&&p.y===y)){steps++;extended=true;segment.lens=true}
  const mirror=(level.mirrors||[]).find(p=>p.x===x&&p.y===y);
  if(mirror&&reflections<2){
   if(mirror.face==='slash'){const nx=-dy,ny=-dx;dx=nx;dy=ny}
   else{const nx=dy,ny=dx;dx=nx;dy=ny}
   segment.mirror=mirror.face;reflections++;
  }
 }
 return{pos:{x,y},path,blocked:null,reflections};
}
export function getShadowPos(pos,dir,level,shadowOffsets){return getShadowTrace(pos,dir,level,shadowOffsets).pos}
