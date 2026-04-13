using LiteDB;
using System;

namespace NotenRechner_FINAL
{
    internal class NotenLogik
    {
        private LiteDatabase db;

        public NotenLogik()
        {
            db = new LiteDatabase(@"NotenRechner.db");
        }

        public void Add(string fach, double wert)
        {
            var col = db.GetCollection<Note>("noten");

            col.Insert(new Note
            {
                Fach = fach,
                Wert = wert
            });


        }
        public void Anzeigen()
        {
            var col = db.GetCollection<Note>("noten");
            Console.Clear();
            foreach (var note in col.FindAll())
            {
                Console.WriteLine($"ID: {note.Id} | Fach: {note.Fach} | Note: {note.Wert}");
            }
            
        }

        public void SchnittAnzeigen()
        {
            var col = db.GetCollection<Note>("noten");
            var noten = col.FindAll().ToList();
            if (noten.Count == 0)
            {
                Console.WriteLine("Keine Noten vorhanden.");
                return;
            }
            double durchschnitt = noten.Average(n => n.Wert);
            Console.WriteLine($"Der aktuelle Notendurchschnitt ist: {durchschnitt:F2}");
        }

        public void Entfernen(int id)
        {
            var col = db.GetCollection<Note>("noten");
            if (col.Delete(id))
            {
                Console.WriteLine("Note erfolgreich entfernt.");
            }
            else
            {
                Console.WriteLine("Note mit der angegebenen ID nicht gefunden.");
            }
        }




    }
}

