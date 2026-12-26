// SPDX-License-Identifier: GPL-3.0-or-later

const kviz = document.getElementById("kviz");
const poruka = document.getElementById("poruka");

document.getElementById("pusti").addEventListener("click", () => izgovori(kviz.dataset.izgovor));

for (const dugme of kviz.querySelectorAll("button")) {
    dugme.addEventListener("click", () => {
        if (dugme.dataset.slovo === kviz.dataset.slovo) {
            dugme.classList.add("tacno");
            poruka.textContent = `Tačno! To je slovo ${dugme.dataset.slovo}.`;
            document.getElementById("sledece").hidden = false;
        } else {
            dugme.disabled = true;
            poruka.textContent = "Nije to slovo, probaj ponovo.";
        }
    });
}
