export function createAudioSystem(getSettings){
 let context=null,musicNodes=null;
 function unlockAudio(){
  if(!context){const C=window.AudioContext||window.webkitAudioContext;if(C){try{context=new C()}catch{context=null}}}
  if(context&&context.state==='suspended')context.resume().catch(()=>{});
  if(getSettings().music)startMusic();
 }
 function tone(freq,duration=.09,type='sine',volume=.035,when=0){
  if(!getSettings().sfx||!context)return;
  const t=context.currentTime+when,osc=context.createOscillator(),gain=context.createGain();
  osc.type=type;osc.frequency.setValueAtTime(freq,t);gain.gain.setValueAtTime(.0001,t);gain.gain.exponentialRampToValueAtTime(volume,t+.012);gain.gain.exponentialRampToValueAtTime(.0001,t+duration);
  osc.connect(gain);gain.connect(context.destination);osc.start(t);osc.stop(t+duration+.02);
 }
 function startMusic(){
  if(!context||musicNodes||!getSettings().music)return;
  const master=context.createGain(),filter=context.createBiquadFilter();master.gain.value=.0001;filter.type='lowpass';filter.frequency.value=720;filter.Q.value=.55;filter.connect(master);master.connect(context.destination);master.gain.setTargetAtTime(.012,context.currentTime,.8);
  const layers=[{f:55,type:'sine',g:.34},{f:82.41,type:'sine',g:.18},{f:110,type:'triangle',g:.10},{f:164.81,type:'sine',g:.055}],oscillators=[];
  layers.forEach(layer=>{const osc=context.createOscillator(),gain=context.createGain();osc.type=layer.type;osc.frequency.value=layer.f;gain.gain.value=layer.g;osc.connect(gain);gain.connect(filter);osc.start();oscillators.push(osc)});
  const lfo=context.createOscillator(),lfoGain=context.createGain();lfo.frequency.value=.075;lfoGain.gain.value=105;lfo.connect(lfoGain);lfoGain.connect(filter.frequency);lfo.start();musicNodes={master,oscillators,lfo};
 }
 function stopMusic(){if(musicNodes){try{musicNodes.master.gain.setTargetAtTime(.0001,context.currentTime,.08);musicNodes.oscillators.forEach(o=>o.stop(context.currentTime+.5));musicNodes.lfo.stop(context.currentTime+.5)}catch{}musicNodes=null}}
 function pauseMusic(){if(musicNodes&&context)musicNodes.master.gain.setTargetAtTime(.0001,context.currentTime,.08)}
 function resumeMusic(){if(musicNodes&&context&&getSettings().music)musicNodes.master.gain.setTargetAtTime(.012,context.currentTime,.18)}
 function effect(kind){
  unlockAudio();
  if(kind==='move')tone(440,.055,'sine',.025);
  if(kind==='turn'){tone(520,.075,'sine',.028);tone(780,.07,'sine',.012,.045)}
  if(kind==='block')tone(135,.11,'triangle',.025);
  if(kind==='button'){tone(660,.11,'sine',.04);tone(880,.16,'sine',.022,.09)}
  if(kind==='door'){tone(220,.3,'sine',.035);tone(330,.35,'sine',.026,.12);tone(494,.4,'sine',.02,.26)}
  if(kind==='win')[523,659,784,1046].forEach((f,i)=>tone(f,.32,'sine',.03,i*.13));
 }
 return{unlockAudio,tone,startMusic,stopMusic,effect,pauseMusic,resumeMusic,contextState:()=>context?.state||'closed',suspend:()=>context?.suspend().catch(()=>{})};
}
