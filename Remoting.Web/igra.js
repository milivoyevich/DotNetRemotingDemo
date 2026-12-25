(function () {
    'use strict';

    var tabla = document.getElementById('tabla');
    var izborVelicine = document.getElementById('velicina');
    var stanje = null;
    var plocice = [];   // plocice[broj] je dugme sa tim brojem
    var red = Promise.resolve();

    function poruka(tekst, klasa) {
        var e = document.getElementById('poruka');
        e.textContent = tekst;
        e.className = klasa || '';
    }

    function napraviPlocice() {
        tabla.textContent = '';
        plocice = [];
        for (var broj = 1; broj < stanje.polja.length; broj++) {
            var p = document.createElement('button');
            p.type = 'button';
            p.className = 'plocica';
            p.textContent = broj;
            p.style.width = p.style.height = 100 / stanje.velicina + '%';
            p.addEventListener('click', pomeriBroj.bind(null, broj));
            plocice[broj] = p;
            tabla.appendChild(p);
        }
        podesiSlova();
    }

    function podesiSlova() {
        if (stanje) tabla.style.fontSize = tabla.clientWidth / stanje.velicina * 0.42 + 'px';
    }

    function nacrtaj() {
        if (plocice.length !== stanje.polja.length) napraviPlocice();
        stanje.polja.forEach(function (broj, polje) {
            if (broj === 0) return;
            var kolona = polje % stanje.velicina;
            var vrsta = Math.floor(polje / stanje.velicina);
            plocice[broj].style.transform = 'translate(' + kolona * 100 + '%,' + vrsta * 100 + '%)';
            plocice[broj].classList.toggle('na-mestu', broj === polje + 1);
        });
        tabla.classList.toggle('slozena', stanje.slozena);
        izborVelicine.value = stanje.velicina;
        document.getElementById('potezi').textContent = 'Potezi: ' + stanje.brojPoteza;
        if (stanje.slozena) {
            poruka('Složeno! Broj poteza: ' + stanje.brojPoteza + '.', 'pobeda');
        } else {
            poruka('Klikni na pločicu u redu ili koloni praznog polja, ili koristi strelice.');
        }
    }

    // Zahtevi idu jedan za drugim, da se brzi potezi ne bi izgubili ili pretekli.
    // napraviTelo se poziva tek kada zahtev dodje na red, nad najnovijim stanjem;
    // ako vrati null, zahtev se preskace.
    function posalji(metod, napraviTelo) {
        red = red.then(function () {
            var telo = napraviTelo ? napraviTelo() : undefined;
            if (telo === null) return;
            return fetch('Igra.ashx', {
                method: metod,
                credentials: 'same-origin',
                headers: telo ? { 'Content-Type': 'application/x-www-form-urlencoded' } : {},
                body: telo
            }).then(function (odgovor) {
                return odgovor.json().then(function (podaci) {
                    if (!odgovor.ok) {
                        poruka(podaci.greska, 'greska');
                        return;
                    }
                    stanje = podaci;
                    nacrtaj();
                });
            }).catch(function () {
                poruka('Veb aplikacija ne odgovara. Probaj ponovo.', 'greska');
            });
        });
    }

    function pomeri(nadjiPolje) {
        posalji('POST', function () {
            if (!stanje || stanje.slozena) return null;
            var polje = nadjiPolje();
            return polje === null ? null : 'akcija=pomeri&polje=' + polje;
        });
    }

    function pomeriBroj(broj) {
        pomeri(function () {
            var polje = stanje.polja.indexOf(broj);
            var prazno = stanje.polja.indexOf(0);
            var n = stanje.velicina;
            var mozePomeranje = polje % n === prazno % n ||
                Math.floor(polje / n) === Math.floor(prazno / n);
            return mozePomeranje ? polje : null;
        });
    }

    // Strelica pomera plocicu u svom smeru, na prazno polje.
    function pomeriStrelicom(dx, dy) {
        pomeri(function () {
            var n = stanje.velicina;
            var prazno = stanje.polja.indexOf(0);
            var kolona = prazno % n - dx;
            var vrsta = Math.floor(prazno / n) - dy;
            if (kolona < 0 || kolona >= n || vrsta < 0 || vrsta >= n) return null;
            return vrsta * n + kolona;
        });
    }

    function novaIgra() {
        var velicina = izborVelicine.value;
        posalji('POST', function () { return 'akcija=nova&velicina=' + velicina; });
    }

    var STRELICE = {
        ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1]
    };

    document.getElementById('nova').addEventListener('click', novaIgra);
    izborVelicine.addEventListener('change', novaIgra);
    window.addEventListener('resize', podesiSlova);
    document.addEventListener('keydown', function (e) {
        var smer = STRELICE[e.key];
        if (!smer || e.ctrlKey || e.altKey || e.metaKey || e.target === izborVelicine) return;
        e.preventDefault();
        pomeriStrelicom(smer[0], smer[1]);
    });

    posalji('GET');
}());
