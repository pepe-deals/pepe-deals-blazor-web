export function cambiarEnlace(url) {
    history.pushState(null, '', url);
}

let movimientoActual = 0;

export function moverScroll(id) {
    const yOffset = -185;
    const movimiento = ++movimientoActual;

    let intentos = 0;
    let ultimaY = null;
    let framesQuieto = 0;

    const cancelar = () => movimientoActual++;
    window.addEventListener('wheel', cancelar, { once: true, passive: true });
    window.addEventListener('touchstart', cancelar, { once: true, passive: true });

    const terminar = () => {
        window.removeEventListener('wheel', cancelar);
        window.removeEventListener('touchstart', cancelar);
    };

    const mover = () => {
        const element = document.getElementById(id);

        if (!element) {
            return false;
        }

        const diferencia = element.getBoundingClientRect().top + yOffset;

        if (Math.abs(diferencia) <= 2) {
            return false;
        }

        window.scrollTo({ top: window.scrollY + diferencia, behavior: 'smooth' });
        return true;
    };

    const vigilar = () => {
        if (movimiento !== movimientoActual) {
            terminar();
            return;
        }

        framesQuieto = window.scrollY === ultimaY ? framesQuieto + 1 : 0;
        ultimaY = window.scrollY;

        if (framesQuieto >= 10) {
            framesQuieto = 0;

            if (++intentos > 4 || !mover()) {
                terminar();
                return;
            }
        }

        requestAnimationFrame(vigilar);
    };

    if (mover()) {
        requestAnimationFrame(vigilar);
    } else {
        terminar();
    }
}