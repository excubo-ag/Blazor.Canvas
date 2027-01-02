window.Excubo = window.Excubo || {};
window.Excubo.Canvas = window.Excubo.Canvas || {
    measureText: (ctx, text) => {
        ctx = window[ctx];
        const m = ctx.measureText(text);
        return Object.fromEntries(
            Object.entries(Object.getOwnPropertyDescriptors(TextMetrics.prototype))
                .filter(([, d]) => typeof d.get === 'function')
                .map(([k]) => [k, m[k]])
        );
    },
    batch: (ctx, ops) => {
        ctx = window[ctx];
        const d = (e) => e.split('.').reduce((o, part) => o[part], window);
        const args = (v) => v == undefined ? [] : Array.isArray(v) ? v : [v];
        for (const op of ops) {
            switch (op.t) {
                case 'S':
                    ctx[op.i] = op.i == 'currentTransform' ? DOMMatrix.fromMatrix(op.v) : op.v;
                    break;
                case 'G':
                    if (op.o1 == 'P') {
                        ctx[op.i] = ctx.createPattern(d(op.o2), op.v);
                    } else {
                        const g = ctx[`create${op.o1 == 'L' ? 'Linear' : 'Radial'}Gradient`](...op.v);
                        for (const cs of op.o2) {
                            g.addColorStop(cs.offset, cs.color);
                        }
                        ctx[op.i] = g;
                    }
                    break;
                case 'I':
                    for (const v of (op.b ? op.v : [op.v])) {
                        ctx[op.i](...args(v));
                    }
                    break;
                case 'C':
                    for (let i = 0, n = op.b ? op.o1.length : 1; i < n; i++) {
                        const o1 = op.b ? op.o1[i] : op.o1;
                        const o2 = op.b ? op.o2[i] : op.o2;
                        const v = op.b ? op.v[i] : op.v;
                        const objs = o2 == undefined ? [d(o1)] : [d(o1), d(o2)];
                        ctx[op.i](...objs, ...args(v));
                    }
                    break;
            }
        }
    }
};