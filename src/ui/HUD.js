import {LEVELS} from '../game/levels/levels.js';
export class HUD {
  constructor(root){this.root=root;this.listeners=new Map();this.performanceMode=false;this.bindActions();this.buildLevelList(1,[]);}
  on(name,callback){if(!this.listeners.has(name))this.listeners.set(name,[]);this.listeners.get(name).push(callback);}
  emit(name,payload){(this.listeners.get(name)||[]).forEach(fn=>fn(payload));}
  bindActions(){
    this.root.querySelectorAll('[data-action]').forEach(button=>button.addEventListener('click',()=>{
      const a=button.dataset.action;
      if(a==='start')this.emit('start');else if(a==='pause')this.emit('pause');else if(a==='resume')this.emit('resume');
      else if(a==='restart')this.emit('restart');else if(a==='menu')this.emit('menu');else if(a==='next')this.emit('next');
      else if(a==='open-levels')this.showPanel('levels-panel');else if(a==='open-settings')this.showPanel('settings-panel');
      else if(a==='close-panels')this.setMode('menu');
      else if(a==='toggle-performance'){this.performanceMode=!this.performanceMode;this.updatePerformanceButton();this.emit('toggle-performance',this.performanceMode);}
    }));
  }
  setMode(mode){
    this.root.querySelectorAll('.overlay,.panel-layer').forEach(n=>n.classList.add('hidden'));
    const playing=mode==='playing';
    ['game-hud','mobile-controls','desktop-hints','objective-bar'].forEach(id=>this.root.querySelector('#'+id).classList.toggle('hidden',!playing));
    if(mode==='menu')this.root.querySelector('#intro-panel').classList.remove('hidden');
  }
  showPanel(id){
    this.root.querySelectorAll('.overlay,.panel-layer').forEach(n=>n.classList.add('hidden'));
    ['game-hud','mobile-controls','objective-bar','desktop-hints'].forEach(k=>this.root.querySelector('#'+k).classList.add('hidden'));
    this.root.querySelector('#'+id)?.classList.remove('hidden');
  }
  setLevel(level,index,progress){
    this.root.querySelector('#chapter-name').textContent=level.chapter;
    this.root.querySelector('#level-name').textContent=level.ar;
    this.root.querySelector('#objective-text').textContent=level.description;
    this.buildLevelList(progress.unlocked,progress.completed);
  }
  updateStatus(active,total,complete,moves){
    this.root.querySelector('#sigil-count').textContent=active+' / '+total;
    this.root.querySelector('#move-count').textContent=moves;
    this.root.querySelector('#objective-text').textContent=complete?'البوابة استجابت. اقترب منها لعبور المنطقة.':'وجّه ظلّك نحو النقوش المضيئة.';
  }
  buildLevelList(unlocked,completed){
    const list=this.root.querySelector('#level-list');if(!list)return;list.innerHTML='';
    LEVELS.forEach((level,index)=>{
      const open=index<unlocked,b=document.createElement('button');
      b.className='level-entry'+(open?'':' locked');b.disabled=!open;
      b.innerHTML=`<span class="entry-number">${String(index+1).padStart(2,'0')}</span><span class="entry-copy"><b>${level.ar}</b><small>${level.name}</small></span><span class="entry-state">${completed.includes(level.id)?'✓':open?'↗':'LOCKED'}</span>`;
      b.addEventListener('click',()=>{if(open)this.emit('select-level',index);});list.appendChild(b);
    });
  }
  showVictory(level,index,progress){
    this.root.querySelector('#victory-title').textContent=level.ar;
    this.root.querySelector('#victory-description').textContent='استجاب المعبد للنور. لقد فتحت طريقًا جديدًا.';
    this.root.querySelector('#victory-count').textContent=level.sigils.length;
    this.root.querySelector('#victory-moves').textContent=this.root.querySelector('#move-count').textContent;
    this.root.querySelector('[data-action="next"]').textContent=index+1<LEVELS.length?'المنطقة التالية ←':'اكتملت الرحلة';
    this.buildLevelList(progress.unlocked,progress.completed);this.showPanel('victory-panel');
  }
  toast(message){
    const node=this.root.querySelector('#toast');node.textContent=message;node.classList.add('visible');
    clearTimeout(this.toastTimer);this.toastTimer=setTimeout(()=>node.classList.remove('visible'),1900);
  }
  updatePerformanceButton(){
    const b=this.root.querySelector('#performance-toggle');b.textContent=this.performanceMode?'ON':'OFF';b.classList.toggle('enabled',this.performanceMode);
  }
}