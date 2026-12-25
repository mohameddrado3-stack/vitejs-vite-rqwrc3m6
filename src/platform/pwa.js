import { Capacitor } from '@capacitor/core';

export function registerPwa() {
  if (!import.meta.env.PROD) return;
  if (Capacitor.isNativePlatform()) return;
  if (!('serviceWorker' in navigator)) return;

  const base = import.meta.env.BASE_URL || './';
  window.addEventListener('load', () => {
    navigator.serviceWorker.register(`${base}sw.js`, { scope: base })
      .catch(error => console.warn('[THE SHADE] Offline cache unavailable:', error));
  }, { once: true });
}
