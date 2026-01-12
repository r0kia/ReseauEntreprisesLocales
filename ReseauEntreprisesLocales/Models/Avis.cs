using System;

namespace ReseauEntreprisesLocales.Models
{
    public class Avis
    {
        public int Id { get; set; }
        public int Note { get; set; }
        public string Commentaire { get; set; }
        public DateTime Date { get; set; }

        // Relations
        public Client Client { get; set; }       // qui a laissé l'avis
        public Service Service { get; set; }     // concerné
    }
}
