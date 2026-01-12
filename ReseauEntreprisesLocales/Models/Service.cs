using ReseauEntreprisesLocales.Models;

public class Service
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Description { get; set; }
    public decimal Prix { get; set; }

    public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Avis> Avis { get; set; } = new List<Avis>();
}