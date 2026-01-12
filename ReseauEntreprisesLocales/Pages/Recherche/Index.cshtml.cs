using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Recherche
{
    public class IndexModel : PageModel
    {
        private readonly IDriver _driver;

        public string SearchTerm { get; set; } = "";
        public List<string> Zones { get; set; } = new();
        public List<string> Secteurs { get; set; } = new();
        public List<(string Id, string Name)> Results { get; set; } = new();

        public IndexModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync(string searchTerm, string zone, string secteur)
        {
            SearchTerm = searchTerm ?? "";

            await using var session = _driver.AsyncSession();

            // Zones et secteurs pour filtres
            var zoneResult = await session.RunAsync("MATCH (z:Zone) RETURN z.name AS name");
            Zones = (await zoneResult.ToListAsync(r => r["name"].As<string>()));

            var secteurResult = await session.RunAsync("MATCH (s:Secteur) RETURN s.name AS name");
            Secteurs = (await secteurResult.ToListAsync(r => r["name"].As<string>()));

            // Recherche entreprises/services
            string query = @"
MATCH (e:Entreprise)
WHERE ($searchTerm='' OR toLower(e.name) CONTAINS toLower($searchTerm))
RETURN e.id AS id, e.name AS name
LIMIT 50";

            var result = await session.RunAsync(query, new { searchTerm });
            Results = (await result.ToListAsync(r => (r["id"].As<string>(), r["name"].As<string>())));
        }
    }
}
