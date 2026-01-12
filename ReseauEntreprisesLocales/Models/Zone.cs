using ReseauEntreprisesLocales.Models;

public class Zone
{
    public int Id { get; set; }
    public string Ville { get; set; }
    public string Quartier { get; set; }

    public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
}

