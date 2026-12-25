/*! Generisano iz frontend/src/tema.ts. Ne menjati rucno; pokrenuti "npm run build". */
// Ucitava se u <head>, pre iscrtavanja, da stranica ne bi zablesnula u pogresnoj temi.
(() => {
    type Tema = 'svetla' | 'tamna';

    const KLJUC = 'tema';
    const sistemTamna = window.matchMedia('(prefers-color-scheme: dark)');

    // localStorage moze da bude zabranjen u pretrazivacu; tada izbor traje do osvezavanja.
    function procitajIzbor(): Tema | null {
        try {
            const izbor = localStorage.getItem(KLJUC);
            return izbor === 'svetla' || izbor === 'tamna' ? izbor : null;
        } catch {
            return null;
        }
    }

    function sacuvajIzbor(tema: Tema): void {
        try {
            localStorage.setItem(KLJUC, tema);
        } catch {
            // Izbor vazi samo za ovu stranicu.
        }
    }

    let izabrana = procitajIzbor();

    function tekuca(): Tema {
        return izabrana ?? (sistemTamna.matches ? 'tamna' : 'svetla');
    }

    function primeni(): void {
        const tema = tekuca();
        document.documentElement.dataset.tema = tema;
        const dugme = document.getElementById('tema');
        if (dugme) dugme.textContent = tema === 'tamna' ? 'Svetla tema' : 'Tamna tema';
    }

    primeni();
    sistemTamna.addEventListener('change', primeni);
    document.addEventListener('DOMContentLoaded', () => {
        primeni();
        document.getElementById('tema')?.addEventListener('click', () => {
            izabrana = tekuca() === 'tamna' ? 'svetla' : 'tamna';
            sacuvajIzbor(izabrana);
            primeni();
        });
    });
})();
