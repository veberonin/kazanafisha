/* ============================================================
   Мини-движок графиков на SVG (без библиотек, работает офлайн).
   Нужен для интерактивных картинок областей интегрирования.
   ============================================================ */
(function () {
  'use strict';
  var NS = 'http://www.w3.org/2000/svg';

  function el(name, attrs) {
    var e = document.createElementNS(NS, name);
    for (var k in attrs) if (attrs[k] !== undefined && attrs[k] !== null) e.setAttribute(k, attrs[k]);
    return e;
  }

  /**
   * Plot(container, opts)
   * opts: { xmin,xmax,ymin,ymax, width,height, pad }
   */
  function Plot(host, opts) {
    opts = opts || {};
    var W = opts.width || 420, H = opts.height || 380;
    var pad = opts.pad || 34;
    var svg = el('svg', { viewBox: '0 0 ' + W + ' ' + H, width: '100%', 'class': 'plot', preserveAspectRatio: 'xMidYMid meet', role: 'img' });
    host.innerHTML = '';
    host.appendChild(svg);

    var P = {
      W: W, H: H, pad: pad, svg: svg,
      xmin: opts.xmin, xmax: opts.xmax, ymin: opts.ymin, ymax: opts.ymax,
      layer: el('g'),

      X: function (x) {
        return pad + (x - this.xmin) / (this.xmax - this.xmin) * (W - 2 * pad);
      },
      Y: function (y) {
        return H - pad - (y - this.ymin) / (this.ymax - this.ymin) * (H - 2 * pad);
      },
      xmin2: opts.xmin, xmax2: opts.xmax,

      clear: function () { while (this.layer.firstChild) this.layer.removeChild(this.layer.firstChild); return this; },
      add: function (node) { this.layer.appendChild(node); return this; },

      grid: function () {
        var g = el('g');
        var xe = this.xmax - this.xmin, ye = this.ymax - this.ymin;
        var stepX = niceStep(xe / 8), stepY = niceStep(ye / 8);
        for (var x = Math.ceil(this.xmin / stepX) * stepX; x <= this.xmax + 1e-9; x += stepX) {
          var sx = this.X(x);
          g.appendChild(el('line', { x1: sx, y1: pad * 0.6, x2: sx, y2: H - pad * 0.6, 'class': 'grid' }));
        }
        for (var y = Math.ceil(this.ymin / stepY) * stepY; y <= this.ymax + 1e-9; y += stepY) {
          var sy = this.Y(y);
          g.appendChild(el('line', { x1: pad * 0.6, y1: sy, x2: W - pad * 0.6, y2: sy, 'class': 'grid' }));
        }
        this.add(g);
        return this;
      },

      axes: function (labels) {
        var g = el('g');
        var x0 = Math.min(Math.max(this.X(0), pad * 0.6), W - pad * 0.6);
        var y0 = Math.min(Math.max(this.Y(0), pad * 0.6), H - pad * 0.6);
        g.appendChild(el('line', { x1: pad * 0.6, y1: y0, x2: W - pad * 0.6, y2: y0, 'class': 'axis' }));
        g.appendChild(el('line', { x1: x0, y1: pad * 0.6, x2: x0, y2: H - pad * 0.6, 'class': 'axis' }));
        // подписи
        var t1 = el('text', { x: W - pad * 0.6 - 4, y: y0 - 6, 'text-anchor': 'end' }); t1.textContent = 'x'; g.appendChild(t1);
        var t2 = el('text', { x: x0 + 7, y: pad * 0.6 + 10 }); t2.textContent = 'y'; g.appendChild(t2);
        var o = el('text', { x: x0 - 6, y: y0 + 14, 'text-anchor': 'end' }); o.textContent = '0'; g.appendChild(o);

        // деления
        var stepX = niceStep((this.xmax - this.xmin) / 8), stepY = niceStep((this.ymax - this.ymin) / 8);
        for (var x = Math.ceil(this.xmin / stepX) * stepX; x <= this.xmax + 1e-9; x += stepX) {
          if (Math.abs(x) < 1e-9) continue;
          var tx = el('text', { x: this.X(x), y: y0 + 14, 'text-anchor': 'middle' });
          tx.textContent = fmt(x); g.appendChild(tx);
        }
        for (var y = Math.ceil(this.ymin / stepY) * stepY; y <= this.ymax + 1e-9; y += stepY) {
          if (Math.abs(y) < 1e-9) continue;
          var ty = el('text', { x: x0 - 6, y: this.Y(y) + 4, 'text-anchor': 'end' });
          ty.textContent = fmt(y); g.appendChild(ty);
        }
        this.add(g);
        return this;
      },

      /** кривая по параметру t: fn(t) -> [x,y] */
      parametric: function (fn, t0, t1, cls, n) {
        n = n || 320;
        var d = '';
        for (var i = 0; i <= n; i++) {
          var p = fn(t0 + (t1 - t0) * i / n);
          if (!p || !isFinite(p[0]) || !isFinite(p[1])) continue;
          d += (d ? 'L' : 'M') + this.X(p[0]).toFixed(2) + ' ' + this.Y(p[1]).toFixed(2);
        }
        this.add(el('path', { d: d, 'class': cls || 'curve' }));
        return this;
      },

      /** график функции y=f(x) */
      fn: function (f, x0, x1, cls) {
        return this.parametric(function (t) { return [t, f(t)]; }, x0, x1, cls);
      },

      /** область между f верх и g низ на [a,b] */
      areaBetween: function (f, g, a, b, cls) {
        var n = 260, up = [], down = [];
        for (var i = 0; i <= n; i++) {
          var x = a + (b - a) * i / n;
          up.push([x, f(x)]); down.push([x, (g ? g(x) : 0)]);
        }
        var d = 'M' + this.X(up[0][0]).toFixed(2) + ' ' + this.Y(up[0][1]).toFixed(2);
        for (var j = 1; j < up.length; j++) d += 'L' + this.X(up[j][0]).toFixed(2) + ' ' + this.Y(up[j][1]).toFixed(2);
        for (var k = down.length - 1; k >= 0; k--) d += 'L' + this.X(down[k][0]).toFixed(2) + ' ' + this.Y(down[k][1]).toFixed(2);
        this.add(el('path', { d: d + 'Z', 'class': cls || 'region' }));
        return this;
      },

      /** закрасить полярную область r<=F(phi) на [p0,p1] (можно с r0 снизу) */
      polarArea: function (F, p0, p1, cls, r0fn) {
        var n = 240, pts = [];
        for (var i = 0; i <= n; i++) {
          var p = p0 + (p1 - p0) * i / n, r = F(p);
          pts.push([r * Math.cos(p), r * Math.sin(p)]);
        }
        var d = 'M' + this.X(pts[0][0]).toFixed(2) + ' ' + this.Y(pts[0][1]).toFixed(2);
        for (var j = 1; j < pts.length; j++) d += 'L' + this.X(pts[j][0]).toFixed(2) + ' ' + this.Y(pts[j][1]).toFixed(2);
        if (r0fn) {
          for (var k = n; k >= 0; k--) {
            var pp = p0 + (p1 - p0) * k / n;
            var rr = (typeof r0fn === 'function' ? r0fn(pp) : 0);
            d += 'L' + this.X(rr * Math.cos(pp)).toFixed(2) + ' ' + this.Y(rr * Math.sin(pp)).toFixed(2);
          }
        }
        this.add(el('path', { d: d + 'Z', 'class': cls || 'region' }));
        return this;
      },

      /** вертикальная полоса (внутренний интеграл по y) */
      vStrip: function (x, y0, y1, cls) {
        this.add(el('line', {
          x1: this.X(x), y1: this.Y(y0), x2: this.X(x), y2: this.Y(y1),
          'class': 'ray', 'stroke-width': 2.4
        }));
        return this;
      },
      hStrip: function (y, x0, x1) {
        this.add(el('line', {
          x1: this.X(x0), y1: this.Y(y), x2: this.X(x1), y2: this.Y(y),
          'class': 'ray', 'stroke-width': 2.4
        }));
        return this;
      },
      ray: function (phi, rmax, cls) {
        this.add(el('line', {
          x1: this.X(0), y1: this.Y(0),
          x2: this.X(rmax * Math.cos(phi)), y2: this.Y(rmax * Math.sin(phi)),
          'class': cls || 'ray'
        }));
        return this;
      },
      dot: function (x, y, r) {
        this.add(el('circle', { cx: this.X(x), cy: this.Y(y), r: r || 3, 'class': 'dot' }));
        return this;
      },
      text: function (x, y, s, dx, dy) {
        var t = el('text', { x: this.X(x) + (dx || 0), y: this.Y(y) + (dy || 0), 'class': 'label' });
        t.textContent = s;
        this.add(t);
        return this;
      },
      render: function () {
        svg.appendChild(this.layer);
        return this;
      }
    };

    P.grid().axes().render();
    // слой данных под осями? проще: данные добавляем в отдельный слой поверх
    var data = el('g');
    svg.appendChild(data);
    P.data = data;
    P.add = function (node) { data.appendChild(node); return this; };
    P.clear = function () { while (data.firstChild) data.removeChild(data.firstChild); return this; };
    return P;
  }

  function niceStep(raw) {
    if (!isFinite(raw) || raw <= 0) return 1;
    var p = Math.pow(10, Math.floor(Math.log10(raw)));
    var m = raw / p;
    var k = m < 1.5 ? 1 : m < 3 ? 2 : m < 7 ? 5 : 10;
    return k * p;
  }
  function fmt(v) {
    var r = Math.round(v * 1000) / 1000;
    if (Math.abs(r - Math.round(r)) < 1e-9) return String(Math.round(r));
    return String(r).replace('.', ',');
  }

  window.Plot = Plot;
  window.plotFmt = fmt;
})();
