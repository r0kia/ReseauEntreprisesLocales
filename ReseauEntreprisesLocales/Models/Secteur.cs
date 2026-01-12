using ReseauEntreprisesLocales.Models;

public class Secteur
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Description { get; set; }

    public List<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
}
