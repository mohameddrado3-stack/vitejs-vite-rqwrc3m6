export function bindGameplayInput({moveChar,rotateLight,undo,restart,openPause,closePause,isActive,isPaused,unlockAudio}) {
 const map={arrowup:[0,-1],w:[0,-1],arrowdown:[0,1],s:[0,1],arrowleft:[-1,0],a:[-1,0],arrowright:[1,0],d:[1,0]};
 const onKeyDown=event=>{if(event.repeat)return;const key=event.key.toLowerCase();if(map[key]&&isActive()){event.preventDefault();moveChar(...map[key]);return}if(key==='q'&&isActive()){event.preventDefault();rotateLight(-1);return}if(key==='e'&&isActive()){event.preventDefault();rotateLight(1);return}if((key==='z'||key==='backspace')&&isActive()){event.preventDefault();undo();return}if(key==='r'&&isActive()){event.preventDefault();restart();return}if(key==='escape'){event.preventDefault();if(isPaused())closePause();else openPause()}};
 document.addEventListener('keydown',onKeyDown);
 document.querySelectorAll('[data-move]').forEach(button=>button.addEventListener('pointerdown',event=>{event.preventDefault();unlockAudio();moveChar(...button.dataset.move.split(',').map(Number))}));
 document.querySelectorAll('[data-turn]').forEach(button=>button.addEventListener('pointerdown',event=>{event.preventDefault();unlockAudio();rotateLight(Number(button.dataset.turn))}));
 return()=>document.removeEventListener('keydown',onKeyDown);
}
