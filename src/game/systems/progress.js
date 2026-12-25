export function readProgress(storageKey,levelCount){
 const defaults={progress:{unlocked:1,best:{},completed:[],lastLevel:0},settings:{}};
 try{const saved=JSON.parse(localStorage.getItem(storageKey)||'null');if(!saved)return defaults;const p=saved.progress||saved;return{progress:{unlocked:Math.max(1,Math.min(levelCount,Number(p.unlocked)||1)),best:p.best&&typeof p.best==='object'?p.best:{},completed:Array.isArray(p.completed)?p.completed:[],lastLevel:Math.max(0,Math.min(levelCount-1,Number(p.lastLevel)||0))},settings:saved.settings&&typeof saved.settings==='object'?saved.settings:{}}}catch{return defaults}
}
export function writeProgress(storageKey,progress,state,settings){try{localStorage.setItem(storageKey,JSON.stringify({unlocked:progress.unlocked,best:progress.best,completed:progress.completed,lastLevel:state.levelIndex,settings}))}catch{}}
