/* ============================================================
   Интерактивные демонстрации: области интегрирования,
   порядок обхода, полярные координаты, поверхности.
   ============================================================ */
(function () {
  'use strict';

  function ready(fn) {
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', fn);
    else fn();
  }

  function renderLimits(host, tex) {
    if (!host) return;
    host.innerHTML = tex;
    if (window.renderMath) window.renderMath(host);
  }

  /* =========================================================
     1. Двойной интеграл: полосы и пределы
     ========================================================= */
  function widgetStrips(root) {
    var host = root.querySelector('[data-plot]');
    if (!host) return;
    var mode = root.dataset.mode || 'y'; // 'y' — сначала по y
    var tabs = root.querySelectorAll('[data-view]');
    var limits = root.querySelector('[data-limits]');
    var sliderWrap = root.querySelector('[data-slider]');
    var slider = root.querySelector('input[type=range]');
    var out = root.querySelector('output');

    var cases = {
      // y-простые: D: 0<=x<=1, x^2<=y<=x
      y: {
        limits: 'D=\\{(x,y):\\ 0\\le x\\le 1,\\ x^2\\le y\\le x\\}',
        xmax: 1.35, ymax: 1.35, xmin: -0.35, ymin: -0.35,
        top: function (x) { return x; },
        bottom: function (x) { return x * x; },
        a: 0, b: 1,
        strip: function (p, t) { p.vStrip(t, t * t, t); },
        integral: '\\iint\\limits_{D} f(x,y)\\,\\mathrm{d}x\\,\\mathrm{d}y=\\int\\limits_{0}^{1}\\mathrm{d}x\\int\\limits_{x^2}^{x} f(x,y)\\,\\mathrm{d}y'
      },
      // x-простые: та же область, но сначала по x
      x: {
        limits: 'D=\\{(x,y):\\ 0\\le y\\le 1,\\ \\color{#ffb454}{y}\\le x\\le \\color{#ffb454}{\\sqrt{y}}\\}',
        xmax: 1.35, ymax: 1.35, xmin: -0.35, ymin: -0.35,
        top: function (x) { return x; },
        bottom: function (x) { return x * x; },
        a: 0, b: 1,
        strip: function (p, t) { p.hStrip(t, t, Math.sqrt(t)); },
        integral: '\\iint\\limits_{D} f\\,\\mathrm{d}x\\,\\mathrm{d}y=\\int\\limits_{0}^{1}\\mathrm{d}y\\int\\limits_{y}^{\\sqrt{y}} f(x,y)\\,\\mathrm{d}x'
      }
    };

    function draw(key, t) {
      var c = cases[key];
      var p = window.Plot(host, { xmin: c.xmin, xmax: c.xmax, ymin: c.ymin, ymax: c.ymax });
      p.areaBetween(c.top, c.bottom, c.a, c.b, 'region');
      p.fn(c.top, c.a, c.b, 'curve');
      p.fn(c.bottom, c.a, c.b, 'curve2');
      c.strip(p, t);
      p.dot(t, c.top(t)); p.dot(t, c.bottom(t));
      p.text(1, 1, 'y=x', 6, -6);
      p.text(0.9, 0.72, 'y=x²', 4, 14);
      renderLimits(limits, '$$' + c.limits + '$$');
      if (out) out.textContent = key === 'y'
        ? 'x = ' + window.plotFmt(t) + '  →  y: ' + window.plotFmt(c.bottom(t)) + '…' + window.plotFmt(c.top(t))
        : 'y = ' + window.plotFmt(t) + '  →  x: ' + window.plotFmt(t) + '…' + window.plotFmt(Math.sqrt(t));
    }

    var key = 'y';
    tabs.forEach(function (b) {
      b.addEventListener('click', function () {
        tabs.forEach(function (x) { x.classList.remove('is-active'); });
        b.classList.add('is-active');
        key = b.dataset.view;
        draw(key, slider ? +slider.value : 0.5);
        var intHost = root.querySelector('[data-integral]');
        if (intHost) renderLimits(intHost, '$$' + cases[key].integral + '$$');
      });
    });
    if (slider) {
      slider.addEventListener('input', function () {
        draw(key, +slider.value);
        if (out) out.parentElement.querySelector('[data-t]').textContent =
          (key === 'y' ? 'x = ' : 'y = ') + window.plotFmt(+slider.value);
      });
    }
    draw(key, slider ? +slider.value : 0.5);
    var intHost = root.querySelector('[data-integral]');
    if (intHost) renderLimits(intHost, '$$' + cases[key].integral + '$$');
  }

  /* =========================================================
     2. Полярные координаты: луч, окружность, кардиоида, лемниската
     ========================================================= */
  function widgetPolar(root) {
    var host = root.querySelector('[data-plot]');
    if (!host) return;
    var tabs = root.querySelectorAll('[data-view]');
    var limits = root.querySelector('[data-limits]');
    var slider = root.querySelector('input[type=range]');
    var out = root.querySelector('output');

    var views = {
      circle: {
        xmin: -1.4, xmax: 2.4, ymin: -1.7, ymax: 1.7,
        F: function () { return 1; },
        area: function (p, t) { p.polarArea(function () { return 1; }, 0, 2 * Math.PI, 'region'); p.ray(t, 1.25); },
        tmax: 2 * Math.PI,
        limits: 'D=\\{(r,\\varphi):\\ 0\\le \\varphi\\le 2\\pi,\\ 0\\le r\\le R\\}',
        tex: '\\iint\\limits_{x^2+y^2\\le R^2} f\\,\\mathrm{d}x\\,\\mathrm{d}y=\\int\\limits_{0}^{2\\pi}\\mathrm{d}\\varphi\\int\\limits_{0}^{R} f\\,r\\,\\mathrm{d}r'
      },
      shifted: {
        // x^2+y^2<=2x  ->  r<=2cos(phi), phi in [-pi/2, pi/2]
        xmin: -0.6, xmax: 2.6, ymin: -1.5, ymax: 1.5,
        F: function (p) { return 2 * Math.cos(p); },
        area: function (p, t) {
          p.polarArea(function (ph) { return 2 * Math.cos(ph); }, -Math.PI / 2, Math.PI / 2, 'region');
          p.ray(t, 2.05);
          p.dot(1, 0, 3);
        },
        tmax: Math.PI,
        tmin: -Math.PI / 2,
        limits: 'D:\\ x^2+y^2\\le 2x \\iff r^2\\le 2r\\cos\\varphi \\iff 0\\le r\\le 2\\cos\\varphi,\\ -\\tfrac{\\pi}{2}\\le\\varphi\\le\\tfrac{\\pi}{2}',
        tex: '\\iint\\limits_{D} f\\,\\mathrm{d}x\\,\\mathrm{d}y=\\int\\limits_{-\\pi/2}^{\\pi/2}\\mathrm{d}\\varphi\\int\\limits_{0}^{2\\cos\\varphi} f\\,r\\,\\mathrm{d}r'
      },
      cardioid: {
        xmin: -1.2, xmax: 2.6, ymin: -1.8, ymax: 1.8,
        F: function (p) { return 1 + Math.cos(p); },
        area: function (p, t) {
          p.polarArea(function (ph) { return 1 + Math.cos(ph); }, 0, 2 * Math.PI, 'region');
          p.ray(t, 2.2);
        },
        tmax: 2 * Math.PI,
        limits: '\\text{кардиоида } \\rho=1+\\cos\\varphi:\\quad 0\\le\\varphi\\le 2\\pi,\\ \\ 0\\le\\rho\\le 1+\\cos\\varphi',
        tex: 'S=\\frac12\\int\\limits_{0}^{2\\pi}(1+\\cos\\varphi)^2\\,\\mathrm{d}\\varphi=\\frac{3\\pi}{2}'
      },
      lemniscate: {
        xmin: -1.9, xmax: 1.9, ymin: -1.3, ymax: 1.3,
        F: function (p) { return Math.sqrt(Math.max(0, 2 * Math.cos(2 * p))); },
        area: function (p, t) {
          [-Math.PI / 4, Math.PI / 4].forEach(function (s) {
            p.polarArea(function (ph) { return Math.sqrt(Math.max(0, 2 * Math.cos(2 * ph))); }, s, s + Math.PI / 2, 'region');
          });
          p.ray(t, 1.5);
        },
        tmax: Math.PI / 2, tmin: 0,
        limits: '\\rho^2=2\\cos 2\\varphi\\ (\\text{лемниската}),\\ -\\tfrac{\\pi}{4}\\le\\varphi\\le\\tfrac{\\pi}{4},\\ 0\\le\\rho\\le\\sqrt{2\\cos2\\varphi}',
        tex: 'S=4\\cdot\\frac12\\int\\limits_{0}^{\\pi/4}2\\cos 2\\varphi\\,\\mathrm{d}\\varphi=2'
      }
    };

    function draw(key, t) {
      var v = views[key];
      var p = window.Plot(host, { xmin: v.xmin, xmax: v.xmax, ymin: v.ymin, ymax: v.ymax });
      // сетка лучей (рисуем ДО области, чтобы область была сверху)
      var NS = 'http://www.w3.org/2000/svg';
      for (var a = 0; a < Math.PI * 2 - 1e-9; a += Math.PI / 8) {
        var ln = document.createElementNS(NS, 'line');
        ln.setAttribute('x1', p.X(0)); ln.setAttribute('y1', p.Y(0));
        ln.setAttribute('x2', p.X(1.45 * Math.cos(a))); ln.setAttribute('y2', p.Y(1.45 * Math.sin(a)));
        ln.setAttribute('class', 'raydim');
        p.add(ln);
      }
      v.area(p, t);
      p.text(0, 0, 'O', -12, 14);
      renderLimits(limits, '$$' + v.limits + '$$');
      var th = root.querySelector('[data-theta]');
      if (th) th.textContent = 'φ = ' + window.plotFmt(t) + ' рад (' + Math.round(t * 180 / Math.PI) + '°)';
    }

    var key = 'circle';
    tabs.forEach(function (b) {
      b.addEventListener('click', function () {
        tabs.forEach(function (x) { x.classList.remove('is-active'); });
        b.classList.add('is-active');
        key = b.dataset.view;
        var v = views[key];
        if (slider) {
          slider.min = v.tmin || 0;
          slider.max = v.tmax;
          slider.value = ((v.tmin || 0) + v.tmax) / 4;
        }
        draw(key, +(slider ? slider.value : 0));
        var intHost = root.querySelector('[data-integral]');
        if (intHost) renderLimits(intHost, '$$' + v.tex + '$$');
      });
    });
    if (slider) slider.addEventListener('input', function () { draw(key, +slider.value); });
    draw(key, 0.9);
    var intHost = root.querySelector('[data-integral]');
    renderLimits(intHost, '$$' + views.circle.tex + '$$');
  }

  /* =========================================================
     3. Смена порядка: две области, где порядок критичен
     ========================================================= */
  function widgetSwap(root) {
    var hostA = root.querySelector('[data-plot-a]');
    var hostB = root.querySelector('[data-plot-b]');
    if (!hostA) return;

    // пример 1: 0<=x<=1, x<=y<=sqrt(x) -> y in [0,1], y^2<=x<=y
    var a = window.Plot(hostA, { xmin: -0.25, xmax: 1.25, ymin: -0.25, ymax: 1.25 });
    a.areaBetween(Math.sqrt, function (x) { return x; }, 0, 1, 'region');
    a.fn(Math.sqrt, 0, 1, 'curve');
    a.fn(function (x) { return x; }, 0, 1, 'curve2');
    a.vStrip(0.4, 0.4, Math.sqrt(0.4));
    a.text(1, 1, 'y=√x', 6, -4); a.text(1, 1, 'y=x', 6, 14);

    var b = window.Plot(hostB, { xmin: -0.25, xmax: 1.25, ymin: -0.25, ymax: 1.25 });
    b.areaBetween(function (y) { return y; }, function (y) { return y * y; }, 0, 1, 'region');
    b.parametric(function (t) { return [Math.sqrt(t), t]; }, 0, 1, 'curve');
    b.parametric(function (t) { return [t, t]; }, 0, 1, 'curve2');
    b.hStrip(0.4, 0.16, 0.4);
    b.text(1, 1, 'x=√y', 6, -4); b.text(1, 1, 'x=y', 6, 14);

    // пример 2: круг/треугольник — иллюстрация «горизонтальные полосы»
    var c = root.querySelector('[data-plot-c]');
    var d = root.querySelector('[data-plot-d]');
    if (c) {
      var cc = window.Plot(c, { xmin: -1.35, xmax: 1.35, ymin: -1.35, ymax: 1.35 });
      cc.polarArea(function () { return 1; }, 0, 2 * Math.PI, 'region');
      cc.vStrip(0.45, -Math.sqrt(1 - 0.2025), Math.sqrt(1 - 0.2025));
      cc.text(0, 1, 'y=+√(1−x²)', -40, -8); cc.text(0, -1, 'y=−√(1−x²)', -40, 16);
      var dd = window.Plot(d, { xmin: -1.35, xmax: 1.35, ymin: -1.35, ymax: 1.35 });
      dd.polarArea(function () { return 1; }, 0, 2 * Math.PI, 'region');
      dd.hStrip(0.45, -Math.sqrt(1 - 0.2025), Math.sqrt(1 - 0.2025));
      dd.text(1, 0, 'x=+√(1−y²)', -70, -8); dd.text(-1, 0, 'x=−√(1−y²)', 4, -8);
    }
  }

  /* =========================================================
     4. Тройной интеграл: тело и порядок обхода
     ========================================================= */
  function widgetTriple(root) {
    var host = root.querySelector('[data-plot]');
    if (!host) return;
    var tabs = root.querySelectorAll('[data-view]');
    var limits = root.querySelector('[data-limits]');

    var views = {
      tetra: {
        xmin: -0.2, xmax: 1.3, ymin: -0.2, ymax: 1.3,
        draw: function (p) {
          p.areaBetween(function (x) { return 1 - x; }, function () { return 0; }, 0, 1, 'region');
          p.fn(function (x) { return 1 - x; }, 0, 1, 'curve');
          p.vStrip(0.4, 0, 0.6);
          p.text(0.5, 0.5, 'x+y=1', -10, -8);
        },
        limits: 'V:\\ x\\ge0,\\ y\\ge0,\\ z\\ge0,\\ x+y+z\\le1\\\\[2pt] \\iiint\\limits_V f\\,\\mathrm{d}V=\\int\\limits_0^1 \\mathrm{d}x\\int\\limits_0^{1-x}\\mathrm{d}y\\int\\limits_0^{1-x-y} f\\,\\mathrm{d}z'
      },
      cyl: {
        xmin: -1.4, xmax: 1.4, ymin: -1.4, ymax: 1.4,
        draw: function (p) {
          p.polarArea(function () { return 1; }, 0, Math.PI * 2, 'region');
          p.ray(0.9, 1);
          p.text(0, 0, 'r=1', -14, 4);
        },
        limits: 'x^2+y^2\\le1,\\ 0\\le z\\le 2\\\\[2pt] \\iiint\\limits_V f\\,\\mathrm{d}V=\\int\\limits_0^{2\\pi}\\!\\mathrm{d}\\varphi\\int\\limits_0^1 r\\,\\mathrm{d}r\\int\\limits_0^2 f(r\\cos\\varphi,\\ r\\sin\\varphi,\\ z)\\,\\mathrm{d}z'
      },
      ball: {
        xmin: -1.3, xmax: 1.3, ymin: -1.3, ymax: 1.3,
        draw: function (p) {
          p.polarArea(function () { return 1; }, 0, Math.PI * 2, 'region');
          for (var i = 0; i < 4; i++) {
            var r = 0.28 * (i + 1);
            p.parametric(function (t) { return [r * Math.cos(t), r * Math.sin(t)]; }, 0, 2 * Math.PI, 'strip2');
          }
          p.text(1, 0, 'R', 6, -6);
        },
        limits: 'x^2+y^2+z^2\\le R^2\\\\[2pt] \\iiint\\limits_V f\\,\\mathrm{d}V=\\int\\limits_0^{2\\pi}\\!\\mathrm{d}\\varphi\\int\\limits_0^{\\pi}\\!\\sin\\theta\\,\\mathrm{d}\\theta\\int\\limits_0^{R} f\\,r^2\\,\\mathrm{d}r'
      }
    };

    function draw(key) {
      var v = views[key];
      var p = window.Plot(host, { xmin: v.xmin, xmax: v.xmax, ymin: v.ymin, ymax: v.ymax });
      v.draw(p);
      renderLimits(limits, '$$' + v.limits + '$$');
    }
    var key = 'tetra';
    tabs.forEach(function (b) {
      b.addEventListener('click', function () {
        tabs.forEach(function (x) { x.classList.remove('is-active'); });
        b.classList.add('is-active');
        draw(b.dataset.view);
      });
    });
    draw(key);
  }

  /* =========================================================
     5. Криволинейный интеграл: разбиение кривой на дуги
     ========================================================= */
  function widgetArc(root) {
    var host = root.querySelector('[data-plot]');
    if (!host) return;
    var slider = root.querySelector('input[type=range]');
    var out = root.querySelector('output');
    var n = slider ? +slider.value : 8;

    function draw(n) {
      var p = window.Plot(host, { xmin: -1.3, xmax: 1.3, ymin: -1.3, ymax: 1.3 });
      // окружность R=1
      p.parametric(function (t) { return [Math.cos(t), Math.sin(t)]; }, 0, 2 * Math.PI, 'curve');
      for (var i = 0; i < n; i++) {
        var t0 = 2 * Math.PI * i / n, t1 = 2 * Math.PI * (i + 1) / n;
        var x0 = Math.cos(t0), y0 = Math.sin(t0), x1 = Math.cos(t1), y1 = Math.sin(t1);
        p.add(line(p, x0, y0, x1, y1));
      }
      p.text(1, 0, 'Δsᵢ', 4, -8);
      if (out) out.textContent = 'n = ' + n + ' дуг';
    }
    function line(p, x0, y0, x1, y1) {
      var e = document.createElementNS('http://www.w3.org/2000/svg', 'line');
      e.setAttribute('x1', p.X(x0)); e.setAttribute('y1', p.Y(y0));
      e.setAttribute('x2', p.X(x1)); e.setAttribute('y2', p.Y(y1));
      e.setAttribute('class', 'ray');
      return e;
    }
    if (slider) slider.addEventListener('input', function () { draw(+slider.value); });
    draw(n);
  }


  /* =========================================================
     6. Площадь между кривыми: полоса и вычисление
     ========================================================= */
  function widgetArea(root) {
    var host = root.querySelector('[data-plot]');
    if (!host) return;
    var slider = root.querySelector('input[type=range]');
    var out = root.querySelector('output');
    var lim = root.querySelector('[data-limits]');

    function draw(x0) {
      var p = window.Plot(host, { xmin: -1.5, xmax: 1.5, ymin: -0.5, ymax: 2.4 });
      p.areaBetween(function (x) { return 2 - x * x; }, function (x) { return x * x; }, -1, 1, 'region');
      p.fn(function (x) { return 2 - x * x; }, -1.5, 1.5, 'curve');
      p.fn(function (x) { return x * x; }, -1.5, 1.5, 'curve2');
      p.vStrip(x0, x0 * x0, 2 - x0 * x0);
      p.dot(x0, x0 * x0); p.dot(x0, 2 - x0 * x0);
      p.text(1, 1, 'y=2−x²', 6, -6);
      p.text(-1, 1, 'y=x²', -46, 4);
      if (lim) renderLimits(lim, '$$S=\\int_{-1}^{1}\\mathrm{d}x\\int_{x^2}^{2-x^2}\\mathrm{d}y=\\dfrac{8}{3}$$');
      if (out) out.textContent = 'x = ' + window.plotFmt(x0) + '  →  y: ' + window.plotFmt(x0 * x0) + '…' + window.plotFmt(2 - x0 * x0);
    }
    if (slider) slider.addEventListener('input', function () { draw(+slider.value); });
    draw(slider ? +slider.value : 0.4);
  }

  ready(function () {
    document.querySelectorAll('[data-widget="strips"]').forEach(widgetStrips);
    document.querySelectorAll('[data-widget="polar"]').forEach(widgetPolar);
    document.querySelectorAll('[data-widget="swap"]').forEach(widgetSwap);
    document.querySelectorAll('[data-widget="triple"]').forEach(widgetTriple);
    document.querySelectorAll('[data-widget="arc"]').forEach(widgetArc);
    document.querySelectorAll('[data-widget="area"]').forEach(widgetArea);
  });
})();
