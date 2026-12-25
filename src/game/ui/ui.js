export function createToastService(getById){let timer=0;return message=>{const element=getById('toast');if(!element)return;element.textContent=message;element.classList.add('show');clearTimeout(timer);timer=setTimeout(()=>element.classList.remove('show'),1900)}}
export function updateHud({level,state,dirs,getById,totalLevels}) {
 getById('levelName').textContent=level.name;getById('chapterName').textContent=level.chapter||'CHAPTER I · AWAKENING';
 getById('levelNumber').textContent=String(state.levelIndex+1).padStart(2,'0')+' / '+String(totalLevels).padStart(2,'0');
 getById('buttonCount').textContent=state.pressedButtons.size+' / '+level.buttons.length;getById('directionName').textContent=dirs[state.lightDir].name;
 getById('moveCount').textContent=state.moves;getById('objectiveText').textContent=level.objective;
 const dots=getById('buttonDots');dots.innerHTML='';level.buttons.forEach(button=>{const dot=document.createElement('i');if(state.pressedButtons.has(button.id))dot.className='on';dots.appendChild(dot)});
}
export function renderLevelCards({levels,progress,getById,onSelect}) {
 const grid=getById('levelGrid');grid.innerHTML='';
 levels.forEach((level,index)=>{const button=document.createElement('button');button.className='level-card';button.disabled=index>=progress.unlocked;button.innerHTML='<b>CHAMBER '+String(index+1).padStart(2,'0')+'</b><span>'+level.ar+'</span><small>'+(progress.completed.includes(index)?'✓ مكتملة':index<progress.unlocked?'مفتوحة':'مقفولة')+(progress.best[index]!=null?' · '+progress.best[index]+' حركة':'')+'</small>';button.addEventListener('click',()=>{if(index<progress.unlocked)onSelect(index)});grid.appendChild(button)});
}
