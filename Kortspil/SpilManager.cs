using System;
using System.Collections.Generic;

class SpilManager
{
    // Samling af alle spil
    public List<Spil> SpilListe = new List<Spil>();

    // Antal spillere (bruges kun til at vise/filtrere)
    public int AntalSpillere = 2;

    private Random rnd = new Random();

    public SpilManager()
    {
        // Opret de spil dit klassediagram viser
        SpilListe.Add(new KrigSpil());
        SpilListe.Add(new BlackjackSpil());
        SpilListe.Add(new FarveDuelSpil());
    }

    public void VisAlleSpil()
    {
        Console.WriteLine("— Tilgængelige spil —");
        for (int i = 0; i < SpilListe.Count; i++)
        {
            Spil s = SpilListe[i];
            Console.WriteLine("- " + s.Navn + " (" + s.Kategori + ")");
        }
        Console.WriteLine();
    }

    // Kan returnere null hvis navnet ikke findes => Spil?
    public Spil? FindSpil(string navn)
    {
        if (navn == null) return null;

        for (int i = 0; i < SpilListe.Count; i++)
        {
            if (string.Equals(SpilListe[i].Navn, navn, StringComparison.OrdinalIgnoreCase))
                return SpilListe[i];
        }
        return null;
    }

    // Tilfældig udvælgelse; kategori kan være null => string?
    public Spil? SurpriseMe(string? kategori)
    {
        List<Spil> egnede = new List<Spil>();

        for (int i = 0; i < SpilListe.Count; i++)
        {
            Spil s = SpilListe[i];
            bool kategoriOk = (kategori == null) || (s.Kategori == kategori);
            bool antalOk = (AntalSpillere >= s.MinSpillere && AntalSpillere <= s.MaxSpillere);

            if (kategoriOk && antalOk)
                egnede.Add(s);
        }

        if (egnede.Count == 0) return null;

        int index = rnd.Next(egnede.Count);
        return egnede[index];
    }
}
