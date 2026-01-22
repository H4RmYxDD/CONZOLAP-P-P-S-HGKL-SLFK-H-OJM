using conzol;

var adat = AdatTarolo.Betoltes();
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

    try
    {
        switch (Console.ReadLine())
        {
            case "1":
                {
                    var nev = ReadString("Név: ");
                    var ar = ReadDouble("Ár: ", 1);
                    var k = ReadInt("Készlet: ", 0);

                    raktar.Hozzaad(new Cukorka
                    {
                        Nev = nev,
                        Ar = ar,
                        KeszletMennyiseg = k
                    });
                    break;
                }


            case "2":
                foreach (var c in raktar.Osszes())
                    Console.WriteLine($"{c.Nev} | {c.Ar} | {c.KeszletMennyiseg}");
                Console.ReadLine();
                break;

            case "3":
                {
                    var regi = ReadString("Régi név: ");

                    Console.Write("Új név (Enter = nincs): ");
                    var ujNev = Console.ReadLine();

                    var ujAr = ReadOptionalDouble("Új ár (Enter = nincs): ");
                    var ujKeszlet = ReadOptionalInt("Új készlet (Enter = nincs): ");

                    raktar.Frissit(regi, ujNev, ujAr, ujKeszlet);
                    break;
                }


            case "4":
                {
                    var nev = ReadString("Törlendő név: ");
                    raktar.Torol(nev);
                    break;
                }


            case "5":
                {
                    var nev = ReadString("Név: ");
                    var m = ReadInt("Mennyiség: ", 1);

                    raktar.Eladas(nev, m);
                    break;
                }


            case "6":
                Riportok(raktar);
                break;

            case "0":
                fut = false;
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hiba: {ex.Message}");
        Console.ReadLine();
    }

    AdatTarolo.Mentes(adat);
}

static void Riportok(RaktarService raktar)
{
    Console.Clear();
    Console.WriteLine("=== RI PORTOK ===\n");

    var legtobb = raktar.LegtobbetEladott();
    if (legtobb.HasValue)
        Console.WriteLine($"Legtöbbet eladott: {legtobb.Value.Nev} ({legtobb.Value.Mennyiseg} db)");
    else
        Console.WriteLine("Még nincs eladás.");

    Console.WriteLine();

    var nemEladottak = raktar.NemEladottCukorkak();
    if (nemEladottak.Any())
    {
        Console.WriteLine("Nem eladott cukorkák:");
        foreach (var c in nemEladottak)
            Console.WriteLine($" - {c.Nev}");
    }
    else
    {
        Console.WriteLine("Minden cukorka el lett adva.");
    }

    Console.WriteLine();
    Console.WriteLine($"Összes árbevétel: {raktar.OsszArbevetel()} Ft");

    Console.WriteLine("\nEnter a visszalépéshez...");
    Console.ReadLine();
}

static string ReadString(string label)
{
    while (true)
    {
        Console.Write(label);
        var input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine("❌ Nem lehet üres!");
    }
}

static int ReadInt(string label, int min = 0)
{
    while (true)
    {
        Console.Write(label);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min)
            return value;

        Console.WriteLine($"❌ Érvénytelen szám (min: {min})!");
    }
}

static double ReadDouble(string label, double min = 0)
{
    while (true)
    {
        Console.Write(label);
        if (double.TryParse(Console.ReadLine(), out double value) && value >= min)
            return value;

        Console.WriteLine($"❌ Érvénytelen szám (min: {min})!");
    }
}

static int? ReadOptionalInt(string label)
{
    Console.Write(label);
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        return null;

    if (int.TryParse(input, out int value) && value >= 0)
        return value;

    Console.WriteLine("❌ Hibás szám, kihagyva.");
    return null;
}


static double? ReadOptionalDouble(string label)
{
    Console.Write(label);
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        return null;

    if (double.TryParse(input, out double value) && value >= 0)
        return value;

    Console.WriteLine("❌ Hibás szám, kihagyva.");
    return null;
}
