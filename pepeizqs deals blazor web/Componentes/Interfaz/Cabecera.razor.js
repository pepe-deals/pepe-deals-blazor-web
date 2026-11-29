export function copiarTexto(text) {
    if (navigator.clipboard) {
        navigator.clipboard.writeText(text);
    }
}

export function teclearBusqueda(inputEl, dotnetRef, delay) {
    let timer;
    inputEl.addEventListener('input', (e) => {
        clearTimeout(timer);

        mostrarSpinner(true);

        timer = setTimeout(async () => {
            await dotnetRef.invokeMethodAsync('EventoTecleoBuscador', e.target.value);
            mostrarSpinner(false);
        }, delay);
    });
}

function mostrarSpinner(visible) {
    const spinner = document.getElementById('spinner-buscador');
    const icono = document.getElementById('icono-buscador');

    if (spinner) spinner.style.display = visible ? 'flex' : 'none';
    if (icono) icono.style.display = visible ? 'none' : 'block';
}

export function toggleBodyScroll(disable) {
    if (disable) {
        document.body.classList.add('no-scroll');
    } else {
        document.body.classList.remove('no-scroll');
    }
}

export function mostrarTooltipBuscador(id) {
    document.getElementById(id).style.display = 'block';
}

export function ocultarTooltipBuscador(id) {
    document.getElementById(id).style.display = 'none';
}

export function actualizarPosicionTooltipBuscador(clientX, clientY, id) {
    var tooltip = document.getElementById(id);
    if (!tooltip) return;

    var tooltipRect = tooltip.getBoundingClientRect();
    var offsetX = 15;
    var offsetY = 15;

    var left, top;

    if (clientX > window.innerWidth / 2) {
        left = clientX - tooltipRect.width - offsetX;
    } else {
        left = clientX + offsetX;
    }

    top = clientY + offsetY;

    if (left < 0) left = offsetX;
    if (left + tooltipRect.width > window.innerWidth) {
        left = window.innerWidth - tooltipRect.width - offsetX;
    }
    if (top + tooltipRect.height > window.innerHeight) {
        top = clientY - tooltipRect.height - offsetY;
    }

    tooltip.style.left = left + 'px';
    tooltip.style.top = top + 'px';
}

let ultimoScrollY = window.scrollY;
let tickingScroll = false;

function alActualizarScroll() {
    const cabeceraSuperiorEl = document.querySelector(".cabecera-superior");
    const scrollActual = window.scrollY;

    if (cabeceraSuperiorEl != null) {
        if (scrollActual <= 0) {
            cabeceraSuperiorEl.classList.remove("oculta");
        } else if (scrollActual > ultimoScrollY) {
            cabeceraSuperiorEl.classList.add("oculta");
        }
    }

    ultimoScrollY = scrollActual;
    tickingScroll = false;
}

function alHacerScroll() {
    if (tickingScroll === false) {
        window.requestAnimationFrame(alActualizarScroll);
        tickingScroll = true;
    }
}

let resizeObserverCabecera = null;

function alMoverTooltipBuscador(e) {
    const boton = e.target.closest?.('[data-tooltip-buscador]');
    if (!boton) return;

    actualizarPosicionTooltipBuscador(e.clientX, e.clientY, boton.dataset.tooltipBuscador);
}

export function iniciarScrollCabecera() {
    window.addEventListener("scroll", alHacerScroll, { passive: true });
    document.addEventListener("mousemove", alMoverTooltipBuscador, { passive: true });

    observarAlturaCabecera();
}

export function destruirScrollCabecera() {
    window.removeEventListener("scroll", alHacerScroll);
    document.removeEventListener("mousemove", alMoverTooltipBuscador);

    if (resizeObserverCabecera != null) {
        resizeObserverCabecera.disconnect();
        resizeObserverCabecera = null;
    }
}

function observarAlturaCabecera() {
    const contenedor = document.querySelector('.contenedor-cabeceras');
    if (!contenedor) return;

    const actualizar = () => {
        const altura = contenedor.getBoundingClientRect().height;
        document.documentElement.style.setProperty('--alturaCabeceraReal', `${altura}px`);
    };

    resizeObserverCabecera = new ResizeObserver(actualizar);
    resizeObserverCabecera.observe(contenedor);

    actualizar();
}

//Login
let recordarSesion = false;

async function enviarLogin(url, datos) {
    const respuesta = await fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(datos)
    });

    if (!respuesta.ok) throw new Error(respuesta.status);

    const { estado } = await respuesta.json();

    if (estado === "ok") location.reload();

    return estado;
}

export function loginCabecera(formulario) {
    recordarSesion = formulario.elements.rememberMe.checked;

    return enviarLogin("/account/login-cabecera", {
        email: formulario.elements.email.value,
        password: formulario.elements.password.value,
        rememberMe: recordarSesion
    });
}

export function login2faCabecera(formulario) {
    return enviarLogin("/account/login2fa-cabecera", {
        codigo: formulario.elements.codigo.value,
        rememberMe: recordarSesion,
        rememberMachine: formulario.elements.rememberMachine.checked
    });
}