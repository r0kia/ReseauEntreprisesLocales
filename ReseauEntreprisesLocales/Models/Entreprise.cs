using System;
using System.Collections.Generic;

namespace ReseauEntreprisesLocales.Models
{
    public class Entreprise
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public DateTime DateCreation { get; set; }

        // Relations
        public List<Secteur> Secteurs { get; set; } = new List<Secteur>();
        public List<Zone> Zones { get; set; } = new List<Zone>();
        public List<Service> Services { get; set; } = new List<Service>();
        public List<Projet> Projets { get; set; } = new List<Projet>();
        public List<EntreprisePartenariat> Partenariats { get; set; } = new List<EntreprisePartenariat>();
    }

    // Classe pour représenter le partenariat Entreprise ↔ Entreprise avec propriétés
    public class EntreprisePartenariat
    {
        public Entreprise Partenaire { get; set; }
        public string Type { get; set; }
        public DateTime DateDebut { get; set; }
    }
}
