using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class SecteurModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Secteurs { get; set; } = new();

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SecteurId { get; set; }

        public SecteurModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Récupérer tous les secteurs
            var result = await session.RunAsync(
                "MATCH (s:Secteur) RETURN s.id AS id, s.nom AS nom ORDER BY s.nom"
            );

            await foreach (var record in result)
            {
                Secteurs.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>()
                });
            }

            // 🔹 Si on veut modifier un secteur
            if (SecteurId.HasValue)
            {
                var r = await session.RunAsync(
                    "MATCH (s:Secteur {id:$id}) RETURN s.nom AS nom",
                    new { id = SecteurId.Value }
                );
                var rec = await r.SingleAsync();
                Nom = rec["nom"].As<string>();
            }
        }

        // 🔹 Création
        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            // Générer un id auto-incrément
            var idResult = await session.RunAsync("MATCH (s:Secteur) RETURN max(s.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(
                "CREATE (s:Secteur {id:$id, nom:$nom})",
                new { id = newId, nom = Nom }
            );

            return RedirectToPage();
        }

        // 🔹 Modification
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!SecteurId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (s:Secteur {id:$id}) SET s.nom=$nom",
                new { id = SecteurId.Value, nom = Nom }
            );

            return RedirectToPage();
        }

        // 🔹 Suppression
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (s:Secteur {id:$id}) DETACH DELETE s",
                new { id }
            );

            return RedirectToPage();
        }
    }
}

