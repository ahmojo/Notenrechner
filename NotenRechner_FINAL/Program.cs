using NotenRechner_FINAL;
using System.Numerics;

NotenLogik logik = new NotenLogik();

while (true)
{
    Console.WriteLine("1 = Taschenrechner");
    Console.WriteLine("2 = Notenrechner-Hinzufügen");
    Console.WriteLine("3 = NotenRechner-Entfernen");
    Console.WriteLine("4 = NotenRechner-Schnitt-Anzeigen");
    Console.WriteLine("5 = Wunschnotenrechner");
    Console.WriteLine("6 = Alle Noten anzeigen");
    Console.WriteLine("0 = Beenden");

    string eingabe = Console.ReadLine();

    if (!int.TryParse(eingabe, out int auswahl))
    {
        Console.WriteLine("Ungültige Eingabe");
        continue;
    }

    if (auswahl == 0)
    {
        break;
    }
    else
    {
        Console.WriteLine($"Du hast {auswahl} gewählt");
    }

    switch (auswahl)
    {
        case 1:
            Console.Clear();
            Taschenrechner();
            break;

        case 2:
            Console.Clear();
            NoteHinzufügen();
            break;

        case 3:
            Console.Clear();
            NoteEntfernen();
            break;

        case 4:
            Console.Clear();
            SchnittAnzeigen();
            break;

        case 5:
            Console.Clear();
            Wunschnotenrechner();
            break;

        case 6:
            Console.Clear();
            AlleNotenAnzeigen();
            break;

        default:
            Console.WriteLine("Ungültige Auswahl");
            break;
    }
}

void Taschenrechner()
{
    while (true)
    {
        Console.WriteLine("Schreibe eine Zahl:");
        string? ersteEingabe = Console.ReadLine();

        if (double.TryParse(ersteEingabe, out double ersteZahl))
        {
            Console.WriteLine($"Eingegebene Zahl: {ersteZahl}");
        }
        else
        {
            Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
        }

        Console.WriteLine("Schreibe eine 2 Zahl:");
        string? zweiteEingabe = Console.ReadLine();

        if (double.TryParse(zweiteEingabe, out double zweiteZahl))
        {
            Console.WriteLine($"Eingegebene Zahl: {zweiteZahl}");
        }
        else
        {
            Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
        }

        Console.WriteLine("Schreibe ein Operationszeichen:");
        string? operation = Console.ReadLine();

        if (operation == "-")
        {
            Console.WriteLine(ersteZahl - zweiteZahl);
        }
        else if (operation == "+")
        {
            Console.WriteLine(ersteZahl + zweiteZahl);
        }
        else if (operation == "*")
        {
            Console.WriteLine(ersteZahl * zweiteZahl);
        }
        else if (operation == "/")
        {
            if (zweiteZahl == 0)
            {
                Console.WriteLine("Division durch 0 nicht möglich");
            }
            else
            {
                Console.WriteLine(ersteZahl / zweiteZahl);
            }
                

        }

        Console.WriteLine("Weiter machen? (j/n)");
        string? weiter = Console.ReadLine();

        if (weiter != "j")
        {
            Console.Clear();
            break;
        }
    }
}

void NoteHinzufügen()
{
    string eingegebenesFach = "";

    while (true)
    {
        Console.WriteLine("Fach eingeben:");
        Console.WriteLine("deu, egsp, eng, fra, frw, iap, mat, spm_2.2, swir");

        string fachEingabe = Console.ReadLine().ToLower();

        if (
            fachEingabe == "deu" ||
            fachEingabe == "egsp" ||
            fachEingabe == "eng" ||
            fachEingabe == "fra" ||
            fachEingabe == "frw" ||
            fachEingabe == "iap" ||
            fachEingabe == "mat" ||
            fachEingabe == "spm_2.2" ||
            fachEingabe == "swir"
        )
        {
            eingegebenesFach = fachEingabe;
            break;
        }
        else
        {
            Console.WriteLine("Ungültiges Fach.");
        }
    }

    while (true)
    {
        Console.WriteLine("Note eingeben (S zum Beenden):");
        string notenEingabe = Console.ReadLine();

        if (notenEingabe.ToLower() == "s")
        {
            Console.Clear();
            break;
        }

        if (double.TryParse(notenEingabe, out double note) &&
            note >= 1 && note <= 6)
        {
            logik.Add(eingegebenesFach, note);
            Console.WriteLine("Note gespeichert.");
        }
        else
        {
            Console.WriteLine("Ungültige Note.");
        }
    }
}

void NoteEntfernen()
{
    while (true)
    {
        logik.Anzeigen();
        Console.WriteLine("ID der zu entfernenden Note eingeben (S zum Beenden):");
        string eingabe = Console.ReadLine();

        if (eingabe?.ToLower() == "s")
        {
            Console.Clear();
            break;
        }

        if (int.TryParse(eingabe, out int notenId))
        {
            logik.Entfernen(notenId);
            Console.WriteLine("Note entfernt.");
        }
        else
        {
            Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
        }
    }
}

void SchnittAnzeigen()
{
    logik.SchnittAnzeigen();
}

void AlleNotenAnzeigen()
{
    logik.Anzeigen();
}

void Wunschnotenrechner()
{
    while (true)
    {
        double[] wunschNoten = { };
        List<double> notenListe = new List<double>(wunschNoten);
        double note = 0.0;
        double gewünschterSchnitt = 0.0;
        bool schnittEingegeben = false;
        double summe = 0.0;
        double anzahlPlusEins = 0.0;
        double maximalPunkte = 0.0;
        double benötigteNote = 0.0;

        while (!schnittEingegeben)
        {
            Console.WriteLine("Willkommen zum Wunschnotenrechner");
            Console.WriteLine("Gebe hier den gewünschten Schnitt ein den du erreichen willst.");
            string schnittEingabe = Console.ReadLine();

            if (schnittEingabe.ToLower() == "0")
            {
                break;
            }

            if (double.TryParse(schnittEingabe, out gewünschterSchnitt) &&
                gewünschterSchnitt >= 0 && gewünschterSchnitt <= 6.0)
            {
                Console.WriteLine($"Der gewünschte Schnitt ist: {gewünschterSchnitt}");
                schnittEingegeben = true;
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
            }
        }

        while (true)
        {
            Console.WriteLine("Schreibe die Noten auf die zu berechnen sind gebe 0 ein um die Eingabe zu beenden");
            string notenEingabe = Console.ReadLine();

            if (notenEingabe.ToLower() == "0")
            {
                break;
            }

            if (double.TryParse(notenEingabe, out note) && note >= 1 && note <= 6.0)
            {
                notenListe.Add(note);
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe. Bitte eine Zahl eingeben.");
            }

            if (notenListe.Count == 0)
            {
                Console.WriteLine("Keine Noten eingegeben.");
            }
        }

        anzahlPlusEins = notenListe.Count + 1;
        maximalPunkte = gewünschterSchnitt * anzahlPlusEins;
        summe = notenListe.Sum();
        benötigteNote = maximalPunkte - summe;

        Console.WriteLine("Für den Schnitt von " + gewünschterSchnitt + " brauchst du diese Note " + benötigteNote);
        break;
    }
}