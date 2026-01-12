using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class ProjetModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Projets { get; set; } = new();

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? ProjetId { get; set; }

        public ProjetModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Récupérer tous les projets
            var result = await session.RunAsync("MATCH (p:Projet) RETURN p.id AS id, p.nom AS nom, p.description AS description ORDER BY p.nom");
            await foreach (var record in result)
            {
                Projets.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Description = record["description"].As<string>()
                });
            }

            // 🔹 Si modification, charger le projet
            if (ProjetId.HasValue)
            {
                var r = await session.RunAsync("MATCH (p:Projet {id:$id}) RETURN p.nom AS nom, p.description AS description", new { id = ProjetId.Value });
                var rec = await r.SingleAsync();
                Nom = rec["nom"].As<string>();
                Description = rec["description"].As<string>();
            }
        }

        // 🔹 Création
        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (p:Projet) RETURN max(p.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync("CREATE (p:Projet {id:$id, nom:$nom, description:$desc})", new { id = newId, nom = Nom, desc = Description });

            return RedirectToPage();
        }

        // 🔹 Modification
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ProjetId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (p:Projet {id:$id}) SET p.nom=$nom, p.description=$desc", new { id = ProjetId.Value, nom = Nom, desc = Description });

            return RedirectToPage();
        }

        // 🔹 Suppression
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (p:Projet {id:$id}) DETACH DELETE p", new { id });

            return RedirectToPage();
        }
    }
}
