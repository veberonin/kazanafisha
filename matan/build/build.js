#!/usr/bin/env node
/**
 * Сборщик страниц сайта.
 * Исходники лежат в build/src/*.html (фрагменты),
 * результат — обычные .html файлы, которые можно открыть
 * двойным кликом без сервера.
 *
 *   node build/build.js
 */
const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
const SRC = path.join(__dirname, 'src');

const NAV = require(path.join(SRC, 'nav.json'));
const PAGES = NAV.filter(p => p.file);
const DEPTH = { 'index.html': 0, 'cheatsheet.html': 0, 'pages/x.html': 1 };


/** Детерминированное перемешивание вариантов теста (чтобы верный ответ не был всегда первым). */
function seeded(seed) {
  let s = seed >>> 0;
  return function () { s = (s * 1664525 + 1013904223) >>> 0; return s / 4294967296; };
}
function shuffleQuizzes(html, seedBase) {
  let n = 0;
  return html.replace(/<div class="quiz__opts">([\s\S]*?)<\/div>/g, (m, inner) => {
    const opts = inner.match(/<button class="quiz__opt"[\s\S]*?<\/button>/g);
    if (!opts || opts.length < 2) return m;
    const rnd = seeded(seedBase + (++n) * 7919);
    const arr = opts.slice();
    for (let i = arr.length - 1; i > 0; i--) {
      const j = Math.floor(rnd() * (i + 1));
      [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    // верный ответ не должен оказаться первым
    const ci = arr.findIndex(o => o.includes('data-correct="1"'));
    if (ci === 0) { const last = arr.length - 1; [arr[0], arr[last]] = [arr[last], arr[0]]; }
    return '<div class="quiz__opts">\n' + arr.join('\n') + '\n  </div>';
  });
}

function pageFile(p) {
  return p.file;
}

function renderPage(meta, bodyHtml) {
  const depth = meta.file.includes('/') ? 1 : 0;
  const prefix = depth ? '../' : '';
  const idx = PAGES.findIndex(p => p.id === meta.id);
  const prev = idx > 0 ? PAGES[idx - 1] : null;
  const next = idx >= 0 && idx < PAGES.length - 1 ? PAGES[idx + 1] : null;

  const pagenav = (meta.id === 'home') ? '' : `
      <div class="pagenav">
        ${prev ? `<a class="prev" href="${prefix}${prev.file.replace(/^pages\//, 'pages/')}"><span>← Назад</span><b>${prev.title}</b></a>` : '<span></span>'}
        ${next ? `<a class="next" href="${prefix}${next.file}"><span>Дальше →</span><b>${next.title}</b></a>` : '<span></span>'}
      </div>`;

  return `<!doctype html>
<html lang="ru">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="color-scheme" content="dark">
<title>${meta.title} — Контрольная по матанализу</title>
<meta name="description" content="${meta.desc || ''}">
<link rel="stylesheet" href="${prefix}vendor/katex/katex.min.css">
<link rel="stylesheet" href="${prefix}assets/css/style.css">
</head>
<body data-page="${meta.id}">
<div class="scrim" id="scrim"></div>
<header class="topbar">
  <button class="topbar__btn" id="menuBtn" aria-label="Меню">☰</button>
  <div class="topbar__title">${meta.title}</div>
  <div class="topbar__progress" id="topProgress">0%</div>
</header>
<div class="app">
  <aside class="sidebar" id="sidebar"></aside>
  <main class="content"><div class="content-inner">
${bodyHtml}
${pagenav}
  </div></main>
</div>
<div id="toast" role="status" aria-live="polite" style="position:fixed;left:50%;bottom:26px;transform:translateX(-50%) translateY(20px);background:#1c2736;border:1px solid #2e3d54;color:#e8eef7;padding:11px 18px;border-radius:12px;font-size:14px;opacity:0;pointer-events:none;transition:.22s;z-index:99;box-shadow:0 12px 30px rgba(0,0,0,.45)"></div>
<style>#toast.show{opacity:1!important;transform:translateX(-50%) translateY(0)!important}</style>
<script src="${prefix}vendor/katex/katex.min.js"></script>
<script src="${prefix}vendor/katex/auto-render.min.js"></script>
<script src="${prefix}assets/js/nav.js"></script>
<script src="${prefix}assets/js/app.js"></script>
${(meta.scripts || '').replace(/\{\{P\}\}/g, prefix)}
</body>
</html>`;
}

// nav.js для клиента генерируется из nav.json (единый источник правды)
const clientNav = NAV.map(p => ({ ...p, scripts: undefined }));
fs.writeFileSync(
  path.join(ROOT, 'assets/js/nav.js'),
  '/* Файл сгенерирован build/build.js из build/src/nav.json — не редактируй вручную. */\n' +
  'window.SITE_NAV = ' + JSON.stringify(clientNav, null, 2) + ';\n',
  'utf8'
);

let built = 0;
for (const meta of PAGES) {
  const srcFile = path.join(SRC, meta.id + '.html');
  if (!fs.existsSync(srcFile)) {
    console.warn('! нет исходника', srcFile);
    continue;
  }
  let body = fs.readFileSync(srcFile, 'utf8');
  // подстановка префикса для относительных ссылок внутри текста
  const depth = meta.file.includes('/') ? 1 : 0;
  const prefix = depth ? '../' : '';
  body = body.replace(/\{\{P\}\}/g, prefix);
  body = shuffleQuizzes(body, meta.id.split('').reduce((a, c) => a + c.charCodeAt(0), 0));
  const out = path.join(ROOT, meta.file);
  fs.mkdirSync(path.dirname(out), { recursive: true });
  fs.writeFileSync(out, renderPage(meta, body), 'utf8');
  built++;
  console.log('✓', meta.file);
}
console.log(`\nСобрано страниц: ${built}`);
