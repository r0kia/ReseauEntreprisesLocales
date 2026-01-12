using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Annonces
{
    public class IndexModel : PageModel
    {
        private readonly IDriver _driver;
        public List<Annonce> Annonces { get; set; } = new();

        public IndexModel(IDriver driver) => _driver = driver;

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                @"MATCH (e:Entreprise)-[:PROPOSE]->(a:Annonce)
                  RETURN a.id AS id, a.titre AS titre, a.description AS description, e.nom AS entrepriseNom"
            );

            await foreach (var record in result)
            {
                Annonces.Add(new Annonce
                {
                    Id = record["id"].As<int>(),
                    Titre = record["titre"].As<string>(),
                    Description = record["description"].As<string>(),
                    EntrepriseNom = record["entrepriseNom"].As<string>()
                });
            }
        }

        public class Annonce
        {
            public int Id { get; set; }
            public string Titre { get; set; }
            public string Description { get; set; }
            public string EntrepriseNom { get; set; }
        }
    }
}
