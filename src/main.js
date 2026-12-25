import './styles/base.css';
import './styles/world.css';
import './styles/panels.css';
import './styles/responsive.css';
import { APP_SHELL } from './ui/shell.js';
import { bootGame } from './game/engine.js';
import { registerPwa } from './platform/pwa.js';

const mount = document.querySelector('#app-root');
if (!mount) throw new Error('Missing #app-root mount element');
mount.innerHTML = APP_SHELL;
bootGame();
registerPwa();
