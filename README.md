# Notenrechner

Konsolenanwendung in C# zum Erfassen und Auswerten von Schulnoten. Die Oberfläche ist deutschsprachig. Gespeicherte Noten liegen in einer lokalen LiteDB-Datenbank und bleiben nach dem Beenden erhalten.

## Funktionen

Nach dem Start erscheint ein Menü:

| Eingabe | Funktion |
| --- | --- |
| `1` | Taschenrechner |
| `2` | Noten hinzufügen |
| `3` | Noten entfernen |
| `4` | Notendurchschnitt anzeigen |
| `5` | Wunschnotenrechner |
| `6` | Alle Noten anzeigen |
| `0` | Programm beenden |

Ungültige Menüeingaben werden abgefangen; das Menü erscheint erneut.

### Taschenrechner

Berechnet zwei Zahlen mit `+`, `-`, `*` oder `/`. Eine Division durch `0` wird abgelehnt. Nach jeder Rechnung kann mit `j` weitergerechnet werden; jede andere Eingabe kehrt zum Hauptmenü zurück.

### Noten hinzufügen

Zuerst wird ein Fachkürzel eingegeben. Erlaubt sind:

`deu`, `egsp`, `eng`, `fra`, `frw`, `iap`, `mat`, `spm_2.2`, `swir`

Danach können nacheinander Noten von `1` bis `6` gespeichert werden. `S` beendet die Eingabe. Jede Note erhält eine automatisch vergebene ID.

### Noten entfernen

Zeigt alle gespeicherten Noten mit ID, Fach und Wert an. Anschließend kann eine Note über ihre ID gelöscht werden. `S` kehrt zum Hauptmenü zurück.

### Notendurchschnitt

Berechnet den ungewichteten Mittelwert aller gespeicherten Noten und gibt ihn mit zwei Nachkommastellen aus. Sind keine Noten vorhanden, erscheint ein entsprechender Hinweis. Der Schnitt wird über alle Fächer gemeinsam gebildet.

### Wunschnotenrechner

Berechnet, welche Note in der nächsten Prüfung nötig ist, um einen gewünschten Schnitt zu erreichen. Die Eingaben dieses Rechners sind unabhängig von den gespeicherten Noten.

1. Gewünschten Schnitt zwischen `0` und `6` eingeben (`0` bricht ab).
2. Bisherige Noten zwischen `1` und `6` eingeben; `0` beendet die Noteneingabe.
3. Das Programm gibt die benötigte nächste Note aus.

Die Berechnung lautet: `gewünschter Schnitt × (Anzahl der Noten + 1) − Summe der bisherigen Noten`.

### Alle Noten anzeigen

Listet jede gespeicherte Note im Format `ID | Fach | Note`.

## Technik

- C#
- .NET 8 (`net8.0`), Konsolenanwendung
- [LiteDB](https://www.litedb.org/) 5.0.21 für die lokale Speicherung
- Visual-Studio-Solution `NotenRechner_FINAL.sln`

Beim Start öffnet die Anwendung die Datei `NotenRechner.db` im aktuellen Arbeitsverzeichnis. LiteDB legt dazu bei Bedarf eine Protokolldatei `NotenRechner-log.db` an.

## Voraussetzungen

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Prüfen, ob das SDK installiert ist:

```bash
dotnet --version
```

## Installation und Start

Repository klonen und in das Projektverzeichnis wechseln:

```bash
git clone https://github.com/ahmojo/Notenrechner.git
cd Notenrechner
```

Abhängigkeiten wiederherstellen und die Anwendung starten:

```bash
dotnet restore NotenRechner_FINAL.sln
dotnet run --project NotenRechner_FINAL
```

Alternativ die Solution `NotenRechner_FINAL.sln` in Visual Studio öffnen und das Projekt `NotenRechner_FINAL` starten.

## Projektstruktur

```text
.
├── README.md
├── NotenRechner_FINAL.sln          # Visual-Studio-Solution
├── .gitignore
└── NotenRechner_FINAL/
    ├── NotenRechner_FINAL.csproj   # Projektdatei, Ziel: .NET 8, Abhängigkeit LiteDB
    ├── Program.cs                  # Menü, Taschenrechner, Wunschnotenrechner, Ein- und Ausgabe
    ├── Note.cs                     # Datenmodell einer Note (Id, Fach, Wert)
    └── NotenLogik.cs               # Speichern, Anzeigen, Löschen und Durchschnitt über LiteDB
```

Die Ordner `bin/` und `obj/` enthalten Build-Ausgaben und werden beim Kompilieren erzeugt.
