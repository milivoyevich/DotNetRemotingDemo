<%@ Page Language="C#" EnableViewState="false" EnableSessionState="false" %>
<!DOCTYPE html>
<html lang="sr-Latn">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Slagalica</title>
    <link rel="stylesheet" href="dist/igra.css" />
    <script src="dist/tema.js"></script>
    <script type="module" src="dist/igra.js"></script>
</head>
<body class="bg-pozadina font-sans text-base text-tekst">
    <main class="mx-auto w-[min(100%-32px,100vh-210px,680px)] min-w-[288px] py-5
                 polozen:grid polozen:w-auto polozen:grid-cols-[min(100vh-24px,60vw)_1fr] polozen:grid-rows-[auto_auto_1fr] polozen:gap-x-6 polozen:px-4 polozen:py-3">
        <div class="mb-2 flex items-center justify-between gap-3 polozen:col-start-2">
            <h1 class="text-[28px] font-bold leading-normal">Slagalica</h1>
            <button type="button" id="tema" class="kontrola">Tamna tema</button>
        </div>
        <div class="mb-4 flex flex-wrap items-center gap-x-2.5 gap-y-2 polozen:col-start-2">
            <label for="velicina">Tabla</label>
            <select id="velicina" class="kontrola">
                <option value="3">3 × 3</option>
                <option value="4" selected="selected">4 × 4</option>
                <option value="5">5 × 5</option>
                <option value="6">6 × 6</option>
                <option value="7">7 × 7</option>
                <option value="8">8 × 8</option>
                <option value="9">9 × 9</option>
                <option value="10">10 × 10</option>
            </select>
            <button type="button" id="nova" class="kontrola glavna">Nova igra</button>
            <span id="potezi" class="ml-auto tabular-nums polozen:ml-0"></span>
        </div>
        <div id="tabla" class="tabla polozen:col-start-1 polozen:row-span-3 polozen:row-start-1 polozen:self-start" role="group" aria-label="Tabla"></div>
        <p id="poruka" class="poruka polozen:col-start-2" role="status">Učitavanje…</p>
    </main>
</body>
</html>
