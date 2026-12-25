export const APP_SHELL = `<main id="game-root">
  <canvas id="world" aria-label="عالم ثلاثي الأبعاد للعبة الظل"></canvas>
  <div class="screen-vignette" aria-hidden="true"></div><div class="film-grain" aria-hidden="true"></div>

  <header id="game-hud" class="game-hud hidden">
    <div class="brand-lockup"><div class="brand-emblem"><span></span></div><div><strong>THE SHADE</strong><small>THE WORLD BETWEEN LIGHTS</small></div></div>
    <div class="chapter-info"><small id="chapter-name">CHAPTER I</small><strong id="level-name">The First Ember</strong></div>
    <div class="hud-right"><div class="sigil-counter"><span class="sigil-dot"></span><b id="sigil-count">0 / 1</b><small>النقوش</small></div><button class="icon-control" data-action="pause" aria-label="إيقاف مؤقت">Ⅱ</button></div>
  </header>

  <div id="mobile-controls" class="mobile-controls hidden">
    <div id="joystick-base" class="joystick-base" aria-label="عصا الحركة"><div class="joystick-ring"></div><div id="joystick-thumb" class="joystick-thumb"></div></div>
    <div class="mobile-actions"><button class="touch-action jump-action" id="jump-button" aria-label="قفز">↑</button><button class="touch-action turn-action" data-turn="-1" aria-label="تدوير الضوء يسارًا">↶</button><button class="touch-action turn-action" data-turn="1" aria-label="تدوير الضوء يمينًا">↷</button></div>
  </div>

  <div id="desktop-hints" class="desktop-hints hidden"><span><kbd>W A S D</kbd> حركة</span><span><kbd>Q / E</kbd> تدوير الضوء</span><span><kbd>SPACE</kbd> قفز</span><span>اسحب لتدوير الكاميرا</span></div>
  <footer id="objective-bar" class="objective-bar hidden"><div class="objective-mark">✧</div><div><small>المهمة الحالية</small><strong id="objective-text">أيقظ النقش الأول.</strong></div><div class="movement-count"><b id="move-count">0</b><small>حركة</small></div></footer>

  <section id="intro-panel" class="overlay">
    <div class="intro-card">
      <div class="intro-rune"><span class="rune-core"></span><i></i><b></b></div>
      <div class="eyebrow">A 3D DARK FANTASY PUZZLE WORLD</div>
      <h1>THE <em>SHADE</em></h1><div class="arabic-title">عــالــم الــظــل</div>
      <p>حين يخفت النور، تبدأ الحكاية.<br><span>THE LIGHT REMEMBERS WHAT DARKNESS HIDES.</span></p>
      <button class="primary-cta" data-action="start">دخول العالم <span>←</span></button>
      <button class="text-cta" data-action="open-levels">خريطة المناطق</button>
      <button class="text-cta" data-action="open-settings">إعدادات الرسوم</button>
      <div class="intro-footer"><span>AN ORIGINAL 3D EXPERIENCE</span><span>V. 2.0</span></div>
    </div>
  </section>

  <section id="pause-panel" class="panel-layer hidden"><div class="modal-card compact">
    <div class="eyebrow">THE WORLD IS WAITING</div><h2>توقف للحظة</h2><p>النور لا يختفي. إنه ينتظر أن توجّهه.</p>
    <button class="primary-cta" data-action="resume">متابعة الرحلة</button><button class="secondary-cta" data-action="restart">إعادة المنطقة</button><button class="text-cta" data-action="menu">العودة للقائمة</button>
  </div></section>

  <section id="levels-panel" class="panel-layer hidden"><div class="modal-card">
    <div class="panel-heading"><div><div class="eyebrow">WORLD MAP</div><h2>خريطة العالم</h2></div><button class="close-control" data-action="close-panels">×</button></div>
    <div id="level-list" class="level-list"></div><p class="panel-note">كل منطقة تكشف جزءًا جديدًا من سرّ الظل.</p>
  </div></section>

  <section id="settings-panel" class="panel-layer hidden"><div class="modal-card compact">
    <div class="panel-heading"><div><div class="eyebrow">WORLD SETTINGS</div><h2>إعدادات العالم</h2></div><button class="close-control" data-action="close-panels">×</button></div>
    <div class="setting-line"><div>وضع الأداء<small>تقليل جودة الظلال والمؤثرات لثبات الإطارات</small></div><button id="performance-toggle" class="switch" data-action="toggle-performance">OFF</button></div>
    <button class="secondary-cta" data-action="close-panels">رجوع</button>
  </div></section>

  <section id="victory-panel" class="panel-layer hidden"><div class="modal-card compact victory-card">
    <div class="victory-symbol">✧</div><div class="eyebrow">THE SEAL IS RESTORED</div><h2 id="victory-title">أضاء الطريق</h2><p id="victory-description">استجاب المعبد للنور.</p>
    <div class="victory-stats"><span><b id="victory-count">0</b><small>نقش مُفعّل</small></span><span><b id="victory-moves">0</b><small>حركة</small></span></div>
    <button class="primary-cta" data-action="next">المنطقة التالية ←</button><button class="text-cta" data-action="menu">القائمة الرئيسية</button>
  </div></section>

  <section id="fatal-error" class="fatal-error hidden" role="alert"></section>
  <div id="toast" class="toast" role="status" aria-live="polite"></div>
</main>`;