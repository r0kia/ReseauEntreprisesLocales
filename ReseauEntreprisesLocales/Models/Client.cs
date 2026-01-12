using System.Collections.Generic;

namespace ReseauEntreprisesLocales.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }

        // Relations
        public List<Service> ServicesAchetes { get; set; } = new List<Service>();
        public List<Avis> AvisLaisse { get; set; } = new List<Avis>();
        public List<Projet> Projets { get; set; } = new List<Projet>();
    }
}
