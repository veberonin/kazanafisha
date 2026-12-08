/* ============================================================
   Общий движок учебного сайта.
   Работает офлайн: KaTeX подключён локально (файл можно открыть
   двойным кликом, без сервера).
   ============================================================ */
(function () {
  'use strict';

  var NAV = window.SITE_NAV || [];
  var STORE_KEY = 'matan.ctrl.v1';
  var pages = NAV.filter(function (p) { return p && p.file; });
  var current = (document.body && document.body.dataset.page) || '';
  var me = pages.filter(function (p) { return p.id === current; })[0] || null;

  /* ---------------- storage ---------------- */
  function load() {
    try { return JSON.parse(localStorage.getItem(STORE_KEY)) || {}; }
    catch (e) { return {}; }
  }
  function save(st) {
    try { localStorage.setItem(STORE_KEY, JSON.stringify(st)); } catch (e) {}
  }
  var state = load();
  state.done = state.done || {};
  state.quiz = state.quiz || {};

  /* ---------------- helpers ---------------- */
  function esc(s) {
    return String(s).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }
  function countDone() {
    return pages.filter(function (p) { return state.done[p.id]; }).length;
  }
  function pct() { return pages.length ? Math.round(countDone() / pages.length * 100) : 0; }

  /* ---------------- KaTeX ---------------- */
  function renderMath(root) {
    if (typeof window.renderMathInElement !== 'function') return;
    try {
      window.renderMathInElement(root || document.body, {
        delimiters: [
          { left: '$$', right: '$$', display: true },
          { left: '\\[', right: '\\]', display: true },
          { left: '$', right: '$', display: false },
          { left: '\\(', right: '\\)', display: false }
        ],
        throwOnError: false,
        strict: false,
        macros: { '\\dd': '\\mathrm{d}', '\\T': '^{\\mathsf{T}}' }
      });
    } catch (e) { console.warn('KaTeX:', e); }
  }
  window.renderMath = renderMath;

  /* ---------------- sidebar ---------------- */
  function buildSidebar() {
    var host = document.getElementById('sidebar');
    if (!host) return;

    var groups = {};
    NAV.forEach(function (p) { (groups[p.group] = groups[p.group] || []).push(p); });

    var html = '';
    html += '<a class="brand" href="index.html">' +
      '<span class="brand__mark">∫</span>' +
      '<span class="brand__body">' +
        '<span class="brand__title">Кратные и криволинейные интегралы</span>' +
        '<span class="brand__sub">Контрольная: теория по символам + разбор задач</span>' +
      '</span></a>';

    html += '<div class="progress-card"><div class="progress-card__row">' +
      '<span>Пройдено тем</span><b id="pCount">0 / ' + pages.length + '</b></div>' +
      '<div class="bar"><div class="bar__fill" id="pBar"></div></div></div>';

    html += '<div class="search-wrap"><input id="navSearch" class="search" type="search" ' +
      'placeholder="Поиск по темам…" autocomplete="off" aria-label="Поиск по сайту">' +
      '<button class="search-clear" id="searchClear" aria-label="Очистить">×</button></div>';

    html += '<nav class="nav" id="navList">';
    Object.keys(groups).forEach(function (g) {
      html += '<div class="nav__group-label">' + esc(g) + '</div>';
      groups[g].forEach(function (p) {
        var active = p.id === current;
        var isDone = !!state.done[p.id];
        if (p.isHub) {
          html += '<a class="nav__item' + (active ? ' is-active' : '') + (isDone ? ' is-done' : '') +
            '" href="' + p.file + '">' +
            (p.icon ? '<span class="nav__num" aria-hidden="true">' + p.icon + '</span>' : '') +
            '<span>' + esc(p.title) + '</span></a>';
          if (p.children && p.children.length) {
            html += '<div class="nav__sub">';
            p.children.forEach(function (c) {
              html += '<a class="nav__subitem" href="' + c.href + '">' + esc(c.title) + '</a>';
            });
            html += '</div>';
          }
        } else {
          var n = p.num || '•';
          html += '<a class="nav__item' + (active ? ' is-active' : '') + (isDone ? ' is-done' : '') +
            '" href="' + p.file + '">' +
            '<span class="nav__num" aria-hidden="true">' + esc(n) + '</span>' +
            '<span>' + esc(p.title) + '</span></a>';
        }
      });
    });
    html += '</nav>';

    html += '<div class="sidebar__foot">Работает без интернета. ' +
      'Прогресс и заметки хранятся в этом браузере. ' +
      '<a href="cheatsheet.html">Шпаргалка →</a></div>';

    host.innerHTML = html;

    // подсветка подпунктов
    if (location.hash) {
      var a = host.querySelector('.nav__subitem[href="' + location.hash + '"]');
      if (a) a.classList.add('is-active');
    }
  }

  function updateProgressUI() {
    var c = document.getElementById('pCount');
    var bar = document.getElementById('pBar');
    var tp = document.getElementById('topProgress');
    if (c) c.textContent = countDone() + ' / ' + pages.length;
    if (bar) bar.style.width = pct() + '%';
    if (tp) tp.textContent = pct() + '%';
  }

  function initSearch() {
    var input = document.getElementById('navSearch');
    var clear = document.getElementById('searchClear');
    if (!input) return;
    var timer = null;

    function run() {
      var q = input.value.trim().toLowerCase();
      clear.classList.toggle('show', !!q);
      document.querySelectorAll('#navList .nav__item').forEach(function (el) {
        el.style.display = !q || el.textContent.toLowerCase().indexOf(q) > -1 ? '' : 'none';
      });
      document.querySelectorAll('#navList .nav__group-label').forEach(function (el) {
        var next = el.nextElementSibling, any = false;
        while (next && !next.classList.contains('nav__group-label')) {
          if (next.classList.contains('nav__item') && next.style.display !== 'none') { any = true; break; }
          next = next.nextElementSibling;
        }
        el.style.display = any ? '' : 'none';
      });
      document.querySelectorAll('.nav__sub').forEach(function (el) { el.style.display = q ? 'none' : ''; });
    }
    input.addEventListener('input', function () {
      clearTimeout(timer); timer = setTimeout(run, 90);
    });
    input.addEventListener('keydown', function (e) {
      if (e.key === 'Escape') { input.value = ''; run(); }
    });
    clear.addEventListener('click', function () { input.value = ''; run(); input.focus(); });
    // горячая клавиша "/"
    document.addEventListener('keydown', function (e) {
      if (e.key === '/' && document.activeElement !== input &&
          !/input|textarea/i.test(document.activeElement.tagName)) {
        e.preventDefault(); input.focus();
      }
    });
  }

  function initMobile() {
    var open = document.getElementById('menuBtn');
    var scrim = document.getElementById('scrim');
    function close() { document.body.classList.remove('nav-open'); }
    if (open) open.addEventListener('click', function () {
      document.body.classList.toggle('nav-open');
    });
    if (scrim) scrim.addEventListener('click', close);
    document.addEventListener('keydown', function (e) {
      if (e.key === 'Escape') close();
    });
    var host = document.getElementById('sidebar');
    if (host) host.addEventListener('click', function (e) {
      if (e.target.closest('a') && window.innerWidth <= 960) close();
    });
  }

  /* ---------------- mark topic read ---------------- */
  function initReadButton() {
    var btn = document.getElementById('markRead');
    if (!btn || !me) return;
    function paint() {
      var d = !!state.done[me.id];
      btn.classList.toggle('is-done', d);
      btn.innerHTML = (d ? '✓ Тема отмечена как пройденная' : 'Отметить тему как пройденную');
    }
    btn.addEventListener('click', function () {
      state.done[me.id] = !state.done[me.id];
      save(state); paint(); updateProgressUI();
      var nav = document.querySelector('#navList a[href="' + me.file + '"]');
      if (nav) nav.classList.toggle('is-done', !!state.done[me.id]);
      var card = document.querySelector('[data-nav-id="' + me.id + '"]');
      if (card) card.classList.toggle('is-done', !!state.done[me.id]);
      if (state.done[me.id]) toast('Тема пройдена. Так держать!');
    });
    paint();
  }

  /* ---------------- toast ---------------- */
  function toast(msg) {
    var el = document.getElementById('toast');
    if (!el) return;
    el.textContent = msg;
    el.classList.add('show');
    clearTimeout(el._t);
    el._t = setTimeout(function () { el.classList.remove('show'); }, 2200);
  }
  window.toast = toast;

  /* ---------------- tasks ---------------- */
  function initTasks() {
    // id задачи = pageId + ':' + index
    document.querySelectorAll('.task').forEach(function (task, i) {
      var tid = current + ':t' + i;
      task.dataset.tid = tid;

      var solveBtn = task.querySelector('[data-act="solve"]');
      var sol = task.querySelector('.solution');
      if (solveBtn && sol) {
        solveBtn.addEventListener('click', function () {
          var open = sol.classList.toggle('open');
          solveBtn.setAttribute('aria-expanded', open ? 'true' : 'false');
          solveBtn.innerHTML = open ? 'Скрыть решение' : 'Показать решение';
          if (open) renderMath(sol);
        });
      }

      var doneBtn = task.querySelector('[data-act="done"]');
      if (doneBtn) {
        var paint = function () {
          var d = !!state.done[tid];
          doneBtn.classList.toggle('is-done', d);
          doneBtn.innerHTML = d ? '✓ Решено' : 'Отметить решённой';
        };
        doneBtn.addEventListener('click', function () {
          state.done[tid] = !state.done[tid];
          save(state); paint();
        });
        paint();
      }
    });
  }

  /* ---------------- quiz ---------------- */
  function initQuiz() {
    document.querySelectorAll('.quiz').forEach(function (q) {
      var opts = Array.prototype.slice.call(q.querySelectorAll('.quiz__opt'));
      var exp = q.querySelector('.quiz__exp');
      var correctIdx = opts.findIndex(function (o) { return o.dataset.correct === '1'; });

      function mark(chosen) {
        opts.forEach(function (o, i) {
          o.classList.remove('is-correct', 'is-wrong');
          if (i === correctIdx) o.classList.add('is-correct');
          else if (i === chosen) o.classList.add('is-wrong');
          o.disabled = true;
        });
        if (exp) exp.classList.add('show');
      }

      opts.forEach(function (o, i) {
        o.addEventListener('click', function () {
          mark(i);
          if (i !== correctIdx) toast('Не совсем — смотри разбор ниже');
          else toast('Верно!');
        });
      });
    });
  }

  /* ---------------- accordion-ish details ---------------- */
  function initDetails() {
    document.querySelectorAll('details').forEach(function (d) {
      d.addEventListener('toggle', function () { if (d.open) renderMath(d); });
    });
  }

  /* ---------------- copy formula ---------------- */
  function initCopy() {
    document.querySelectorAll('.formula').forEach(function (f) {
      f.title = 'Кликни, чтобы скопировать формулу в буфер обмена';
      f.style.cursor = 'pointer';
      f.addEventListener('click', function () {
        var txt = f.getAttribute('data-copy') || f.textContent.trim();
        if (navigator.clipboard) {
          navigator.clipboard.writeText(txt).then(function () { toast('Формула скопирована'); });
        }
      });
    });
  }

  /* ---------------- init ---------------- */
  function initHomeCards() {
    document.querySelectorAll('[data-nav-id]').forEach(function (el) {
      el.classList.toggle('is-done', !!state.done[el.dataset.navId]);
    });
  }

  function init() {
    buildSidebar();
    updateProgressUI();
    initSearch();
    initMobile();
    initReadButton();
    initHomeCards();
    initTasks();
    initQuiz();
    initDetails();
    initCopy();
    renderMath(document.body);
    if (me) document.title = me.title + ' — Контрольная по матанализу';
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else { init(); }
})();
