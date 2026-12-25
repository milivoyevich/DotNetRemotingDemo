// src/igra.ts
/*! Generisano iz frontend/src/igra.ts. Ne menjati rucno; pokrenuti "npm run build". */
function element(id, tip) {
	const e = document.getElementById(id);
	if (!(e instanceof tip)) throw new Error("Nedostaje element: " + id);
	return e;
}
var tabla = element("tabla", HTMLDivElement);
var izborVelicine = element("velicina", HTMLSelectElement);
var potezi = element("potezi", HTMLSpanElement);
var porukaElement = element("poruka", HTMLParagraphElement);
var stanje = null;
/** Kljuc je broj na plocici. */
var plocice = /* @__PURE__ */ new Map();
var red = Promise.resolve();
function poruka(tekst, vrsta) {
	porukaElement.textContent = tekst;
	porukaElement.classList.toggle("greska", vrsta === "greska");
	porukaElement.classList.toggle("pobeda", vrsta === "pobeda");
}
function napraviPlocice(s) {
	tabla.textContent = "";
	plocice.clear();
	for (let broj = 1; broj < s.polja.length; broj++) {
		const p = document.createElement("button");
		p.type = "button";
		p.className = "plocica";
		p.textContent = String(broj);
		p.style.width = p.style.height = 100 / s.velicina + "%";
		p.addEventListener("click", () => pomeriBroj(broj));
		plocice.set(broj, p);
		tabla.appendChild(p);
	}
	podesiSlova();
}
function podesiSlova() {
	if (stanje) tabla.style.fontSize = tabla.clientWidth / stanje.velicina * .42 + "px";
}
function nacrtaj(s) {
	if (plocice.size !== s.polja.length - 1) napraviPlocice(s);
	s.polja.forEach((broj, polje) => {
		const p = plocice.get(broj);
		if (!p) return;
		const kolona = polje % s.velicina;
		const vrsta = Math.floor(polje / s.velicina);
		p.style.transform = `translate(${kolona * 100}%, ${vrsta * 100}%)`;
		p.classList.toggle("na-mestu", broj === polje + 1);
	});
	tabla.classList.toggle("slozena", s.slozena);
	izborVelicine.value = String(s.velicina);
	potezi.textContent = "Potezi: " + s.brojPoteza;
	if (s.slozena) poruka(`Složeno! Broj poteza: ${s.brojPoteza}.`, "pobeda");
	else poruka("Klikni na pločicu u redu ili koloni praznog polja, ili koristi strelice.");
}
async function zahtev(metod, telo) {
	try {
		const podaci = await (await fetch("Igra.ashx", {
			method: metod,
			credentials: "same-origin",
			body: telo
		})).json();
		if ("greska" in podaci) {
			poruka(podaci.greska, "greska");
			return;
		}
		stanje = podaci;
		nacrtaj(podaci);
	} catch {
		poruka("Veb aplikacija ne odgovara. Probaj ponovo.", "greska");
	}
}
function uRed(posao) {
	red = red.then(posao);
}
/** nadjiPolje se poziva tek kada potez dodje na red, nad najnovijim stanjem. */
function pomeri(nadjiPolje) {
	uRed(() => {
		if (!stanje || stanje.slozena) return;
		const polje = nadjiPolje(stanje);
		if (polje === null) return;
		return zahtev("POST", new URLSearchParams({
			akcija: "pomeri",
			polje: String(polje)
		}));
	});
}
function pomeriBroj(broj) {
	pomeri(({ polja, velicina: n }) => {
		const polje = polja.indexOf(broj);
		const prazno = polja.indexOf(0);
		return polje % n === prazno % n || Math.floor(polje / n) === Math.floor(prazno / n) ? polje : null;
	});
}
/** Strelica pomera plocicu u svom smeru, na prazno polje. */
function pomeriStrelicom(dx, dy) {
	pomeri(({ polja, velicina: n }) => {
		const prazno = polja.indexOf(0);
		const kolona = prazno % n - dx;
		const vrsta = Math.floor(prazno / n) - dy;
		if (kolona < 0 || kolona >= n || vrsta < 0 || vrsta >= n) return null;
		return vrsta * n + kolona;
	});
}
function novaIgra() {
	const velicina = izborVelicine.value;
	uRed(() => zahtev("POST", new URLSearchParams({
		akcija: "nova",
		velicina
	})));
}
var STRELICE = /* @__PURE__ */ new Map([
	["ArrowLeft", [-1, 0]],
	["ArrowRight", [1, 0]],
	["ArrowUp", [0, -1]],
	["ArrowDown", [0, 1]]
]);
element("nova", HTMLButtonElement).addEventListener("click", novaIgra);
izborVelicine.addEventListener("change", novaIgra);
window.addEventListener("resize", podesiSlova);
document.addEventListener("keydown", (e) => {
	const smer = STRELICE.get(e.key);
	if (!smer || e.ctrlKey || e.altKey || e.metaKey || e.target === izborVelicine) return;
	e.preventDefault();
	pomeriStrelicom(...smer);
});
uRed(() => zahtev("GET"));
