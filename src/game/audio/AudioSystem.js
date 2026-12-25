export class AudioSystem {
  constructor(){this.context=null;this.master=null;this.enabled=true;}
  unlock(){
    if(!this.enabled)return;
    if(!this.context){const C=window.AudioContext||window.webkitAudioContext;if(!C)return;this.context=new C();this.master=this.context.createGain();this.master.gain.value=.22;this.master.connect(this.context.destination);}
    if(this.context.state==='suspended')this.context.resume();
  }
  tone(freq,duration=.12,wave='sine',volume=.22,slide=0){
    this.unlock();if(!this.context||!this.master||!this.enabled)return;const now=this.context.currentTime,o=this.context.createOscillator(),g=this.context.createGain();
    o.type=wave;o.frequency.setValueAtTime(freq,now);if(slide)o.frequency.exponentialRampToValueAtTime(Math.max(30,freq+slide),now+duration);
    g.gain.setValueAtTime(.0001,now);g.gain.exponentialRampToValueAtTime(volume,now+.015);g.gain.exponentialRampToValueAtTime(.0001,now+duration);
    o.connect(g);g.connect(this.master);o.start(now);o.stop(now+duration+.02);
  }
  rotate(){this.tone(290,.18,'triangle',.14,150);}
  activate(){this.tone(420,.3,'sine',.16,220);setTimeout(()=>this.tone(660,.28,'sine',.12,110),90);}
  portal(){this.tone(180,.5,'sawtooth',.09,420);setTimeout(()=>this.tone(520,.75,'sine',.12,200),130);}
  step(){this.tone(75+Math.random()*18,.045,'sine',.025,-12);}
  dispose(){this.context?.close();this.context=null;}
}