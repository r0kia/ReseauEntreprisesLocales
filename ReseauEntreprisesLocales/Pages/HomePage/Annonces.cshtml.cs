using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.HomePage
{
    public class AnnoncesModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Annonces { get; set; } = new();

        public AnnoncesModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            var annoncesResult = await session.RunAsync("MATCH (a:Annonce) RETURN a.id AS id, a.titre AS titre, a.description AS description, a.emailContact AS emailContact, a.datePublication AS datePublication");
            await foreach (var record in annoncesResult)
            {
                Annonces.Add(new
                {
                    Id = record["id"].As<int>(),
                    Titre = record["titre"].As<string>(),
                    Description = record["description"].As<string>(),
                    EmailContact = record["emailContact"].As<string>(),
                    DatePublication = record["datePublication"].As<string>()
                });
            }
        }
    }
}
