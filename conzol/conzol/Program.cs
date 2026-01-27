using conzol;

var adat = Adatok.Betoltes();
var raktar = new RaktarService(adat.Products, adat.Orders);

bool fut = true;

while (fut)
{
    Console.Clear();
    Console.WriteLine("1. Hozzáadás");
    Console.WriteLine("2. Listázás");
    Console.WriteLine("3. Szerkesztés");
    Console.WriteLine("4. Törlés");
    Console.WriteLine("5. Eladás");
    Console.WriteLine("6. Riportok");
    Console.WriteLine("0. Kilépés");
    Console.Write("Választás: ");

    try
    {
        var valasz = Console.ReadLine();

        switch (valasz)
        {
            case "1":
                Console.Write("Név: ");
                var nev = Console.ReadLine()?.Trim();
                while (string.IsNullOrWhiteSpace(nev))
                {
                    Console.Write("Nem lehet üres, újra: ");
                    nev = Console.ReadLine()?.Trim();
                }

                double ar;
                Console.Write("Ár: ");
                while (!double.TryParse(Console.ReadLine(), out ar) || ar < 1)
                {
                    Console.Write("Érvénytelen ár (min 1), próbáld újra: ");
                }

                int keszlet;
                Console.Write("Készlet: ");
                while (!int.TryParse(Console.ReadLine(), out keszlet) || keszlet < 0)
                {
                    Console.Write("Érvénytelen készlet (>=0), újra: ");
                }

                raktar.Hozzaad(new Cukorka { Nev = nev, Ar = ar, KeszletMennyiseg = keszlet });
                break;

            case "2":  
                Console.WriteLine();
                foreach (var c in raktar.Osszes())
                    Console.WriteLine($"{c.Nev} | {c.Ar} Ft | {c.KeszletMennyiseg} db");

                Console.ReadLine();
                break;

             
            case "3":   
                Console.Write("Melyik cukorkát módosítod? ");
                var regiNev = Console.ReadLine()?.Trim();

                Console.Write("Új név (Enter, ha nem változik): ");
                var ujNev = Console.ReadLine();

                Console.Write("Új ár (Enter = marad): ");
                var arSzoveg = Console.ReadLine();
                double? ujAr = null;
                if (!string.IsNullOrWhiteSpace(arSzoveg))
                {
                    if (double.TryParse(arSzoveg, out double a) && a >= 0) ujAr = a;
                    else Console.WriteLine("Hibás ár, figyelmen kívül hagyom.");
                }

                Console.Write("Új készlet (Enter = marad): ");
                var ksz = Console.ReadLine();
                int? ujKeszlet = null;
                if (!string.IsNullOrWhiteSpace(ksz))
                {
                    if (int.TryParse(ksz, out int k) && k >= 0) ujKeszlet = k;
                    else Console.WriteLine("Hibás készlet, kihagyva.");
                }

                raktar.Frissit(regiNev, ujNev, ujAr, ujKeszlet);
                break;

            case "4":   
                Console.Write("Melyik cukorkát töröljük? ");
                var torolNev = Console.ReadLine()?.Trim();
                raktar.Torol(torolNev);
                break;

            case "5":
                Console.Write("Mit adsz el? ");
                var eladNev = Console.ReadLine()?.Trim();

                int menny;
                Console.Write("Mennyit? ");
                while (!int.TryParse(Console.ReadLine(), out menny) || menny <= 0)
                {
                    Console.Write("Érvénytelen mennyiség (>0): ");
                }

                raktar.Eladas(eladNev, menny);
                break;

            case "6":  
                Console.Clear();
                Console.WriteLine("=== Riportok ===\n");

                var legtobb = raktar.LegtobbetEladott();
                if (legtobb.HasValue)
                    Console.WriteLine($"Legtöbb eladás: {legtobb.Value.Nev} — {legtobb.Value.Mennyiseg} db");
                else
                    Console.WriteLine("Még nincs eladás.");

                Console.WriteLine();

                var nemEladott = raktar.NemEladottCukorkak();
                if (nemEladott.Any())
                {
                    Console.WriteLine("Amiket még nem vittek el:");
                    foreach (var x in nemEladott)
                        Console.WriteLine($" - {x.Nev}");
                }
                else
                {
                    Console.WriteLine("Mindenből volt már eladás.");
                }

                Console.WriteLine();
                Console.WriteLine($"Összes bevétel: {raktar.OsszArbevetel()} Ft");

                Console.WriteLine("\nEnter a visszalépéshez...");
                Console.ReadLine();
                break;

            case "0":
                fut = false;
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hiba történt: {ex.Message}");
        Console.ReadLine();
    }

    Adatok.Mentes(adat);
}
