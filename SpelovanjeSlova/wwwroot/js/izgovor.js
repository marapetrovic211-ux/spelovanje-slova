// SPDX-License-Identifier: GPL-3.0-or-later

// Zajednička funkcija za sve stranice: izgovara tekst na engleskom
function izgovori(tekst) {
    speechSynthesis.cancel(); // prekida prethodni izgovor
    const poruka = new SpeechSynthesisUtterance(tekst);
    poruka.lang = "en-US";
    const glas = speechSynthesis.getVoices().find(g => g.lang.startsWith("en"));
    if (glas) poruka.voice = glas;
    // brzina sa klizača; stranica bez klizača (Kviz) koristi 0.8
    const klizac = document.getElementById("brzina");
    poruka.rate = klizac ? Number(klizac.value) : 0.8;
    speechSynthesis.speak(poruka);
}
