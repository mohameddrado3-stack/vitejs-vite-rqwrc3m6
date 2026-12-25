import './styles/base.css';
import './styles/game.css';
import './styles/mobile.css';
import { APP_SHELL } from './ui/shell.js';
import { HUD } from './ui/HUD.js';
import { Game } from './game/core/Game.js';
import { registerPwa } from './platform/pwa.js';

const mount = document.querySelector('#app-root');
if (!mount) throw new Error('Missing #app-root mount element');
mount.innerHTML = APP_SHELL;

const hud = new HUD(mount);
const fatal = message => {
  const box = document.getElementById('fatal-error');
  if (box) {
    box.textContent = message;
    box.classList.remove('hidden');
  }
};

try {
  const game = new Game({ canvas: document.getElementById('world'), hud });
  hud.on('start', () => game.start());
  hud.on('pause', () => game.pause());
  hud.on('resume', () => game.resume());
  hud.on('restart', () => game.restartLevel());
  hud.on('menu', () => game.returnToMenu());
  hud.on('next', () => game.nextLevel());
  hud.on('rotate', direction => game.rotateLight(direction));
  hud.on('jump', () => game.jump());
  hud.on('select-level', index => game.loadLevel(index));
  hud.on('toggle-performance', enabled => game.setPerformanceMode(enabled));
  await game.init();
  registerPwa();
} catch (error) {
  console.error('[THE SHADE] Startup failed:', error);
  fatal('تعذر تشغيل المشهد ثلاثي الأبعاد. حدّث Android System WebView أو جرّب وضع الأداء.');
}