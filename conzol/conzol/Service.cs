namespace conzol;

public class RaktarService
{
    private readonly List<Cukorka> _cukorkak;
    private readonly List<Eladas> _eladasok;

    public RaktarService(List<Cukorka> cukorkak, List<Eladas> eladasok)
    {
        _cukorkak = cukorkak;
        _eladasok = eladasok;
    }

    public List<Cukorka> Osszes() => _cukorkak;

    public Cukorka KeresNevAlapjan(string nev) =>
        _cukorkak.FirstOrDefault(c =>
            c.Nev.Equals(nev, StringComparison.OrdinalIgnoreCase));

    public void Hozzaad(Cukorka uj)
    {
        if (_cukorkak.Any(c => c.Nev.Equals(uj.Nev, StringComparison.OrdinalIgnoreCase)))
            throw new Exception("Ilyen nevű cukorka már létezik.");

        _cukorkak.Add(uj);
    }

    // ✏️ SZERKESZTÉS
    public void Frissit(string regiNev, string ujNev, double? ujAr, int? ujKeszlet)
    {
        var c = KeresNevAlapjan(regiNev);
        if (c == null) throw new Exception("Cukorka nem található.");

        if (!string.IsNullOrWhiteSpace(ujNev)) c.Nev = ujNev;
        if (ujAr.HasValue) c.Ar = ujAr.Value;
        if (ujKeszlet.HasValue) c.KeszletMennyiseg = ujKeszlet.Value;
    }

    // 🗑️ TÖRLÉS
    public void Torol(string nev)
    {
        var c = KeresNevAlapjan(nev);
        if (c == null) throw new Exception("Cukorka nem található.");

        _cukorkak.Remove(c);
    }

    // 💰 ELADÁS
    public void Eladas(string nev, int mennyiseg)
    {
        var c = KeresNevAlapjan(nev);
        if (c == null) throw new Exception("Cukorka nem található.");
        if (mennyiseg <= 0 || mennyiseg > c.KeszletMennyiseg)
            throw new Exception("Érvénytelen mennyiség.");

        c.KeszletMennyiseg -= mennyiseg;

        _eladasok.Add(new Eladas
        {
            Nev = c.Nev,
            Mennyiseg = mennyiseg,
            EladasiAr = c.Ar,
            Datum = DateTime.Now
        });
    }

    // ===== RI PORTOK =====

    public (string Nev, int Mennyiseg)? LegtobbetEladott()
    {
        if (_eladasok.Count == 0) return null;

        return _eladasok
            .GroupBy(e => e.Nev, StringComparer.OrdinalIgnoreCase)
            .Select(g => (g.Key, g.Sum(x => x.Mennyiseg)))
            .OrderByDescending(x => x.Item2)
            .First();
    }

    public List<Cukorka> NemEladottCukorkak()
    {
        var eladott = _eladasok
            .Select(e => e.Nev)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet();

        return _cukorkak
            .Where(c => !eladott.Contains(c.Nev))
            .ToList();
    }

    public double OsszArbevetel() =>
        _eladasok.Sum(e => e.Mennyiseg * e.EladasiAr);
}
