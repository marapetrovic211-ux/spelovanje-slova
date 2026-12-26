// SPDX-License-Identifier: GPL-3.0-or-later

const tabelaSlova = document.getElementById("slova");

// Server je u atribut data-izgovor upisao rečnik slovo -> izgovor (JSON)
const IZGOVOR = JSON.parse(tabelaSlova.dataset.izgovor);

function izgovori(tekst) {
    speechSynthesis.cancel(); // prekida prethodni izgovor
    const poruka = new SpeechSynthesisUtterance(tekst);
    poruka.lang = "en-US";
    const glas = speechSynthesis.getVoices().find(g => g.lang.startsWith("en"));
    if (glas) poruka.voice = glas;
    poruka.rate = Number(document.getElementById("brzina").value); // brzina sa klizača
    speechSynthesis.speak(poruka);
}

async function prikaziSlike(slovo) {
    // Zahtev ide Razor stranici: metoda OnGetReci u Index.cshtml.cs
    const odgovor = await fetch(`?handler=Reci&slovo=${slovo}`);
    if (!odgovor.ok) return;
    const reci = await odgovor.json();

    document.getElementById("naslov").textContent = `Reči na slovo ${slovo}`;
    document.getElementById("broj-reci").textContent = `Ovo slovo ima ${reci.length} reči`;
    const tabela = document.getElementById("slike");
    tabela.innerHTML = "";
    const red = tabela.insertRow();

    for (const rec of reci) {
        const celija = red.insertCell();
        const slika = document.createElement("img");
        slika.src = rec.slika;
        slika.alt = rec.naziv;
        const prevod = document.createElement("div");
        prevod.className = "prevod";
        prevod.textContent = rec.prevod;
        celija.append(slika, rec.naziv, prevod);
        // klik na sliku: reč, pa spelovanje slovo po slovo
        celija.addEventListener("click", () => {
            const slovaReci = [...rec.naziv.toUpperCase()]
                .filter(s => s in IZGOVOR)
                .map(s => IZGOVOR[s]);
            izgovori(`${rec.naziv}. ${slovaReci.join(", ")}.`);
        });
    }

    const rezultat = document.getElementById("rezultat");
    rezultat.hidden = false;
    rezultat.scrollIntoView({ behavior: "smooth", block: "nearest" });
}

// Dugmad za slova je već napravio Razor; ovde samo dodajemo događaje
for (const dugme of tabelaSlova.querySelectorAll("button")) {
    const slovo = dugme.dataset.slovo;
    dugme.addEventListener("mouseenter", () => izgovori(IZGOVOR[slovo]));
    dugme.addEventListener("click", () => {
        document.querySelector(".izabrano")?.classList.remove("izabrano");
        dugme.classList.add("izabrano");
        izgovori(IZGOVOR[slovo]);
        prikaziSlike(slovo);
    });
}

// Pregledač dozvoljava zvuk tek posle prvog klika na stranici
document.getElementById("zvuk").addEventListener("click", e => {
    izgovori("Hello!");
    e.target.textContent = "🔊 Zvuk je uključen";
});
