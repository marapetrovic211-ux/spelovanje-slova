// SPDX-License-Identifier: GPL-3.0-or-later
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpelovanjeSlova.Pages;

public class KvizModel : PageModel
{
    // Slova koja se prikazuju kao dugmad
    public string Slova { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    // Slovo koje učenik treba da prepozna
    public char TrazenoSlovo { get; private set; }

    // Kako se traženo slovo izgovara (rečnik je u Index.cshtml.cs)
    public string Izgovor => IndexModel.Izgovor[TrazenoSlovo.ToString()];

    // Na svako otvaranje stranice server nasumično bira slovo
    public void OnGet()
    {
        TrazenoSlovo = Slova[Random.Shared.Next(Slova.Length)];
    }
}
