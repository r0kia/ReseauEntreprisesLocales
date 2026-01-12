using System.Collections.Generic;

namespace ReseauEntreprisesLocales.Models
{
    public class Employe
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Poste { get; set; }

        // Relations
        public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
        public List<Projet> Projets { get; set; } = new List<Projet>();
    }
}
