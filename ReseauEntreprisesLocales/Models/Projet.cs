using ReseauEntreprisesLocales.Models;

public class Projet
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Description { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }

    public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Employe> Employes { get; set; } = new List<Employe>();
}