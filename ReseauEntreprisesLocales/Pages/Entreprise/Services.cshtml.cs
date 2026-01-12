using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReseauEntreprisesLocales.Pages.Entreprise
{
    public class ServicesModel : PageModel
    {
        private readonly IDriver _driver;
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; } // Id de l'entreprise



        [BindProperty(SupportsGet = true)]
        public int? ServiceId { get; set; }

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty]
        public decimal Prix { get; set; }

        public string EntrepriseName { get; set; }
        public List<dynamic> Services { get; set; } = new();

        public ServicesModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Nom de l'entreprise
            var info = await session.RunAsync("MATCH (e:Entreprise {id:$id}) RETURN e.nom AS name", new { id = Id });
            var rec = await info.SingleOrDefaultAsync();
            EntrepriseName = rec?["name"].As<string>() ?? "";

            // 🔹 Tous les services de l'entreprise
            var result = await session.RunAsync(
                "MATCH (e:Entreprise {id:$id})-[:PROPOSE]->(s:Service) " +
                "RETURN s.id AS id, s.nom AS nom, s.description AS description, s.prix AS prix",
                new { id = Id }
            );

            await foreach (var r in result)
            {
                Services.Add(new
                {
                    Id = r["id"].As<int>(),
                    Nom = r["nom"].As<string>(),
                    Description = r["description"].As<string>(),
                    Prix = r["prix"].As<decimal>()
                });
            }

            // 🔹 Préremplir pour modification
            if (ServiceId.HasValue)
            {
                var s = await session.RunAsync(
                    "MATCH (s:Service {id:$id}) RETURN s.nom AS nom, s.description AS description, s.prix AS prix",
                    new { id = ServiceId.Value }
                );
                var srv = await s.SingleAsync();
                Nom = srv["nom"].As<string>();
                Description = srv["description"].As<string>();
                Prix = srv["prix"].As<decimal>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var maxIdResult = await session.RunAsync("MATCH (s:Service) RETURN max(s.id) AS maxId");
            var maxIdRec = await maxIdResult.SingleAsync();
            int newId = maxIdRec["maxId"].As<int>() + 1;

            await session.RunAsync(
                "MATCH (e:Entreprise {id:$id}) " +
                "CREATE (s:Service {id:$sid, nom:$nom, description:$desc, prix:$prix}) " +
                "CREATE (e)-[:PROPOSE]->(s)",
                new { id = Id, sid = newId, nom = Nom, desc = Description, prix = Prix }
            );

            return RedirectToPage(new { Id });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ServiceId.HasValue) return RedirectToPage(new { Id });

            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (s:Service {id:$id}) " +
                "SET s.nom=$nom, s.description=$desc, s.prix=$prix",
                new { id = ServiceId.Value, nom = Nom, desc = Description, prix = Prix }
            );

            return RedirectToPage(new { Id });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (s:Service {id:$id}) DETACH DELETE s", new { id });
            return RedirectToPage(new { Id });
        }
    }
}
