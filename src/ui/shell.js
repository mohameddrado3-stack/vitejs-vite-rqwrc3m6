export const APP_SHELL = String.raw`<div id="app">
 <canvas id="world" aria-label="عالم لعبة الظل"></canvas><div class="ambient"></div><div class="noise"></div>
 <div id="hud">
  <div class="topbar">
   <div class="brand-mini"><div class="brand-mark"></div><div><div class="brand-name">THE SHADE</div><div class="brand-sub">EVERY LIGHT CASTS A SHADOW</div></div></div>
   <div class="level-meta"><div><div class="eyebrow" id="chapterName">CHAPTER I · AWAKENING</div><strong id="levelName">First Reflection</strong></div><div style="width:1px;height:24px;background:var(--line)"></div><div><div class="eyebrow">LEVEL</div><strong id="levelNumber">01 / 05</strong></div></div>
   <div class="hud-actions">
    <button class="icon-btn" id="undoTop" aria-label="تراجع عن آخر حركة" title="تراجع"><svg viewBox="0 0 24 24"><path d="M9 14 4 9l5-5"/><path d="M4 9h9a6 6 0 0 1 0 12h-2"/></svg></button>
    <button class="icon-btn" id="restartTop" aria-label="إعادة المرحلة" title="إعادة"><svg viewBox="0 0 24 24"><path d="M20 7v5h-5"/><path d="M20 12a8 8 0 1 1-2.3-5.6L20 9"/></svg></button>
    <button class="icon-btn" id="pauseTop" aria-label="إيقاف مؤقت" title="إيقاف مؤقت"><svg viewBox="0 0 24 24"><path d="M8 5v14M16 5v14"/></svg></button>
   </div>
  </div>
  <div class="side-info">
   <div class="info-card"><div class="info-label">الأزرار المُفعّلة</div><div class="info-value" id="buttonCount">0 / 1</div><div class="status-dots" id="buttonDots"></div></div>
   <div class="info-card"><div class="info-label">اتجاه الضوء</div><div class="info-value" id="directionName">شرق · EAST</div></div>
   <div class="info-card"><div class="info-label">عدد الحركات</div><div class="info-value" id="moveCount">0</div></div>
  </div>
  <div class="controls-hint">
   <div class="hint-card"><small>حركة الشخصية</small><div class="key-row"><span>MOVE</span><span><kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd></span></div><div class="key-row"><span>ARROWS</span><span>↑ ↓ ← →</span></div></div>
   <div class="hint-card"><small>تدوير الضوء</small><div class="key-row"><span>COUNTER</span><kbd>Q</kbd></div><div class="key-row"><span>CLOCKWISE</span><kbd>E</kbd></div></div>
  </div>
  <div class="bottom-bar">
   <div class="objective"><small>OBJECTIVE · الهدف</small><strong id="objectiveText">حرّك الظل إلى الرمز لتفعيل البوابة.</strong></div>
   <div class="action-row">
    <button class="action-btn" id="hintBtn"><span>تلميح</span><span>✧</span></button>
    <button class="action-btn" id="undoBtn"><svg viewBox="0 0 24 24"><path d="M9 14 4 9l5-5"/><path d="M4 9h9a6 6 0 0 1 0 12h-2"/></svg><span>تراجع</span></button>
    <button class="action-btn" id="restartBtn"><svg viewBox="0 0 24 24"><path d="M20 7v5h-5"/><path d="M20 12a8 8 0 1 1-2.3-5.6L20 9"/></svg><span>إعادة</span></button>
   </div>
  </div>
  <div class="mobile-controls">
   <div class="dpad" aria-label="لوحة حركة الشخصية">
    <button class="pad-btn pad-up" data-move="0,-1" aria-label="تحريك لأعلى"><svg viewBox="0 0 24 24"><path d="m6 14 6-6 6 6"/></svg></button>
    <button class="pad-btn pad-left" data-move="-1,0" aria-label="تحريك لليسار"><svg viewBox="0 0 24 24"><path d="m14 6-6 6 6 6"/></svg></button>
    <div class="pad-btn pad-center" aria-hidden="true">✦</div>
    <button class="pad-btn pad-right" data-move="1,0" aria-label="تحريك لليمين"><svg viewBox="0 0 24 24"><path d="m10 6 6 6-6 6"/></svg></button>
    <button class="pad-btn pad-down" data-move="0,1" aria-label="تحريك لأسفل"><svg viewBox="0 0 24 24"><path d="m6 10 6 6 6-6"/></svg></button>
   </div>
   <div class="turn-stack">
    <button class="turn-btn" data-turn="-1" aria-label="تدوير الضوء عكس عقارب الساعة"><svg viewBox="0 0 24 24"><path d="M7 7H3v-4"/><path d="M3 7a9 9 0 1 1-1 8"/></svg></button>
    <button class="turn-btn" data-turn="1" aria-label="تدوير الضوء مع عقارب الساعة"><svg viewBox="0 0 24 24"><path d="M17 7h4v-4"/><path d="M21 7a9 9 0 1 0 1 8"/></svg></button>
   </div>
  </div>
 </div>
 <div id="toast" class="toast" role="status" aria-live="polite"></div>
 <section id="mainScreen" class="screen">
  <div class="panel"><div class="menu-content">
   <div class="crest"><div class="crest-core"></div></div>
   <div class="overline">A CINEMATIC PUZZLE EXPERIENCE</div>
   <h1 class="game-title">THE SHADE</h1><div class="ar-title">الظِل</div>
   <p class="tagline">حين يتحرك النور، يستيقظ ما لا تراه.<br><span dir="ltr">Every light casts a shadow.</span></p>
   <div class="menu-buttons">
    <button class="menu-btn primary" id="continueBtn">ابدأ الرحلة</button>
    <button class="menu-btn" id="levelsBtn">اختيار المرحلة</button>
    <button class="menu-btn" id="settingsBtn">الإعدادات</button>
   </div>
   <div class="menu-foot">AN ORIGINAL PUZZLE WORLD · 2026</div>
  </div></div>
 </section>
 <section id="levelsScreen" class="screen hidden">
  <div class="panel"><div class="panel-head"><div><h2>خريطة الرحلة</h2><p>اختر غرفة سبق أن فتحتها.</p></div><button class="close-btn" data-close="levelsScreen" aria-label="إغلاق">×</button></div><div class="level-grid" id="levelGrid"></div></div>
 </section>
 <section id="settingsScreen" class="screen hidden">
  <div class="panel"><div class="panel-head"><div><h2>الإعدادات</h2><p>اضبط التجربة كما تفضّل.</p></div><button class="close-btn" data-close="settingsScreen" aria-label="إغلاق">×</button></div>
   <div class="settings-list">
    <div class="setting-row"><div>المؤثرات الصوتية<small>أصوات الحركة والتفاعل</small></div><button class="toggle on" id="sfxToggle" aria-label="تفعيل المؤثرات الصوتية"></button></div>
    <div class="setting-row"><div>الموسيقى المحيطية<small>نغمة خلفية هادئة</small></div><button class="toggle on" id="musicToggle" aria-label="تفعيل الموسيقى"></button></div>
    <div class="setting-row"><div>تقليل الحركة<small>تقليل الجزيئات وانتقالات الكاميرا</small></div><button class="toggle" id="motionToggle" aria-label="تقليل الحركة"></button></div>
    <div class="setting-row"><div>الأداء المحسّن<small>تقليل المؤثرات على الأجهزة الضعيفة</small></div><button class="toggle" id="performanceToggle" aria-label="وضع الأداء"></button></div>
   </div>
   <div class="modal-actions"><button class="menu-btn" id="resetProgressBtn">مسح التقدم</button></div>
  </div>
 </section>
 <section id="pauseScreen" class="screen hidden">
  <div class="panel"><div class="menu-content"><div class="overline">PAUSED</div><h2 style="font-size:26px;margin:9px 0 23px">توقف للحظة</h2><div class="menu-buttons">
   <button class="menu-btn primary" id="resumeBtn">متابعة اللعب</button><button class="menu-btn" id="pauseRestartBtn">إعادة المرحلة</button><button class="menu-btn" id="pauseLevelsBtn">خريطة المراحل</button><button class="menu-btn" id="pauseHomeBtn">القائمة الرئيسية</button>
  </div></div></div>
 </section>
 <section id="winScreen" class="screen hidden">
  <div class="panel win-panel"><div class="win-symbol">✧</div><div class="overline">REFLECTION RESTORED</div><h2 style="font-size:27px;margin:9px 0 0">أضاء الطريق</h2><p class="muted" id="winLevelName" style="font-size:12px;margin:8px 0 0">First Reflection</p>
   <div class="win-stats"><div class="win-stat"><b id="winMoves">0</b><small>حركة</small></div><div class="win-stat"><b id="winBest">—</b><small>أفضل نتيجة</small></div></div>
   <div class="divider"></div><div class="menu-buttons"><button class="menu-btn primary" id="nextLevelBtn">الغرفة التالية ←</button><button class="menu-btn" id="replayBtn">إعادة الغرفة</button><button class="menu-btn" id="winMapBtn">خريطة الرحلة</button></div>
  </div>
 </section>
</div>`;
