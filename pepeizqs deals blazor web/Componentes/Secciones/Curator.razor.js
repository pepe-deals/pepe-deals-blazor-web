export function cargarVideos() {
	setTimeout(() => {
		const videos = document.querySelectorAll('.video-autoplay');

		if (videos.length === 0) {
			return;
		}

		const observer = new IntersectionObserver((entries) => {
			entries.forEach(entry => {
				const video = entry.target;

				if (entry.isIntersecting) {
					const playPromise = video.play();

					if (playPromise !== undefined) {
						playPromise.catch(error => {
							console.log("Autoplay bloqueado:", error);
						});
					}
				} else {
					video.pause();
				}
			});
		}, {
			threshold: 0.5
		});

		videos.forEach(video => observer.observe(video));
	}, 100);
}

let observador = null;
let barraObservada = null;

export function observarBarra() {
	const barra = document.getElementById('barra-curator');
	const centinela = document.getElementById('centinela-curator');

	if (!barra || !centinela || barra === barraObservada) return;

	desconectarBarra();

	const top = parseInt(getComputedStyle(barra).top) || 0;

	observador = new IntersectionObserver(([entrada]) => {
		const pegada = !entrada.isIntersecting && entrada.boundingClientRect.top < entrada.rootBounds.top;
		barra.classList.toggle('pegada', pegada);
	}, { rootMargin: `-${top}px 0px 0px 0px` });

	observador.observe(centinela);
	barraObservada = barra;
}

export function desconectarBarra() {
	observador?.disconnect();
	observador = null;
	barraObservada = null;
}