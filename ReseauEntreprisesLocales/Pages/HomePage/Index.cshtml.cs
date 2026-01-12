using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.HomePage
{
    public class IndexModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Services { get; set; } = new();
        public List<dynamic> Secteurs { get; set; } = new();
        public List<dynamic> Zones { get; set; } = new();
        public List<dynamic> Avis { get; set; } = new();

        public IndexModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Services
            var servicesResult = await session.RunAsync("MATCH (s:Service) RETURN s.id AS id, s.nom AS nom, s.description AS description, s.prix AS prix");
            await foreach (var record in servicesResult)
            {
                Services.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Description = record["description"].As<string>(),
                    Prix = record["prix"].As<double>()
                });
            }

            // Secteurs
            var secteursResult = await session.RunAsync("MATCH (sec:Secteur) RETURN sec.id AS id, sec.nom AS nom, sec.description AS description");
            await foreach (var record in secteursResult)
            {
                Secteurs.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Description = record["description"].As<string>()
                });
            }

            // Zones
            var zonesResult = await session.RunAsync("MATCH (z:Zone) RETURN z.id AS id, z.nom AS nom, z.ville AS ville, z.quartier AS quartier");
            await foreach (var record in zonesResult)
            {
                Zones.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Ville = record["ville"].As<string>(),
                    Quartier = record["quartier"].As<string>()
                });
            }

            // Avis
            var avisResult = await session.RunAsync("MATCH (c:Client)-[r:LAISSE_AVIS]->(a:Avis) RETURN c.nom AS clientNom, c.prenom AS clientPrenom, a.id AS id, a.commentaire AS commentaire, a.note AS note, a.date AS date");
            await foreach (var record in avisResult)
            {
                Avis.Add(new
                {
                    Id = record["id"].As<int>(),
                    ClientNom = record["clientNom"].As<string>(),
                    ClientPrenom = record["clientPrenom"].As<string>(),
                    Commentaire = record["commentaire"].As<string>(),
                    Note = record["note"].As<int>(),
                    Date = record["date"].As<string>()
                });
            }
        }
    }
}
