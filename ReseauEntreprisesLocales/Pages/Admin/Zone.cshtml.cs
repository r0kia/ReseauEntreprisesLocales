using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class ZoneModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Zones { get; set; } = new();

        [BindProperty]
        public string Nom { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int? ZoneId { get; set; }

        public ZoneModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Liste des zones
            var result = await session.RunAsync(
                "MATCH (z:Zone) RETURN z.id AS id, z.nom AS nom ORDER BY z.id"
            );

            await foreach (var record in result)
            {
                Zones.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>()
                });
            }

            // 🔹 Pré-remplissage pour modification
            if (ZoneId.HasValue)
            {
                var zone = await session.RunAsync(
                    "MATCH (z:Zone {id:$id}) RETURN z.nom AS nom",
                    new { id = ZoneId.Value }
                );

                var r = await zone.SingleAsync();
                Nom = r["nom"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var maxIdResult = await session.RunAsync(
                "MATCH (z:Zone) RETURN coalesce(max(z.id),0) AS maxId"
            );
            int newId = maxIdResult.SingleAsync().Result["maxId"].As<int>() + 1;

            await session.RunAsync(
                "CREATE (z:Zone {id:$id, nom:$nom})",
                new { id = newId, nom = Nom }
            );

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ZoneId.HasValue)
                return RedirectToPage();

            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (z:Zone {id:$id}) SET z.nom=$nom",
                new { id = ZoneId.Value, nom = Nom }
            );

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (z:Zone {id:$id}) DETACH DELETE z",
                new { id }
            );

            return RedirectToPage();
        }
    }
}
