using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReseauEntreprisesLocales.Pages.Entreprise
{
    public class IndexModel : PageModel
    {
        private readonly IDriver _driver;

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; } // Id de l'entreprise connectée

        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Services { get; set; } = new();
        public List<string> Avis { get; set; } = new();

        public IndexModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                @"MATCH (e:Entreprise {id:$id})
                  OPTIONAL MATCH (e)-[:PROPOSE]->(s:Service)
                  OPTIONAL MATCH (c:Client)-[:LAISSE_AVIS]->(e)
                  RETURN e.nom AS nom,
                         e.description AS description,
                         collect(DISTINCT s.nom) AS services,
                         collect(DISTINCT c.nom) AS avis",
                new { id = Id }
            );

            var record = await result.SingleOrDefaultAsync();
            if (record == null) return;

            Name = record["nom"].As<string>();
            Description = record["description"].As<string>();
            Services = record["services"].As<List<string>>();
            Avis = record["avis"].As<List<string>>();
        }
    }
}
