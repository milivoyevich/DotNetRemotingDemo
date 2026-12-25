// src/tema.ts
/*! Generisano iz frontend/src/tema.ts. Ne menjati rucno; pokrenuti "npm run build". */
(() => {
	const KLJUC = "tema";
	const sistemTamna = window.matchMedia("(prefers-color-scheme: dark)");
	function procitajIzbor() {
		try {
			const izbor = localStorage.getItem(KLJUC);
			return izbor === "svetla" || izbor === "tamna" ? izbor : null;
		} catch {
			return null;
		}
	}
	function sacuvajIzbor(tema) {
		try {
			localStorage.setItem(KLJUC, tema);
		} catch {}
	}
	let izabrana = procitajIzbor();
	function tekuca() {
		return izabrana ?? (sistemTamna.matches ? "tamna" : "svetla");
	}
	function primeni() {
		const tema = tekuca();
		document.documentElement.dataset.tema = tema;
		const dugme = document.getElementById("tema");
		if (dugme) dugme.textContent = tema === "tamna" ? "Svetla tema" : "Tamna tema";
	}
	primeni();
	sistemTamna.addEventListener("change", primeni);
	document.addEventListener("DOMContentLoaded", () => {
		primeni();
		document.getElementById("tema")?.addEventListener("click", () => {
			izabrana = tekuca() === "tamna" ? "svetla" : "tamna";
			sacuvajIzbor(izabrana);
			primeni();
		});
	});
})();
