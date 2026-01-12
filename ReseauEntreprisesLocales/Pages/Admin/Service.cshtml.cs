using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class ServiceModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Services { get; set; } = new();

        [BindProperty]
        public string Nom { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int? ServiceId { get; set; }

        public ServiceModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Liste des services
            var result = await session.RunAsync(
                "MATCH (s:Service) RETURN s.id AS id, s.nom AS nom ORDER BY s.id"
            );

            await foreach (var record in result)
            {
                Services.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>()
                });
            }

            // 🔹 Pré-remplissage pour modification
            if (ServiceId.HasValue)
            {
                var service = await session.RunAsync(
                    "MATCH (s:Service {id:$id}) RETURN s.nom AS nom",
                    new { id = ServiceId.Value }
                );

                var r = await service.SingleAsync();
                Nom = r["nom"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var maxIdResult = await session.RunAsync(
                "MATCH (s:Service) RETURN coalesce(max(s.id),0) AS maxId"
            );
            int newId = maxIdResult.SingleAsync().Result["maxId"].As<int>() + 1;

            await session.RunAsync(
                "CREATE (s:Service {id:$id, nom:$nom})",
                new { id = newId, nom = Nom }
            );

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ServiceId.HasValue)
                return RedirectToPage();

            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (s:Service {id:$id}) SET s.nom=$nom",
                new { id = ServiceId.Value, nom = Nom }
            );

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (s:Service {id:$id}) DETACH DELETE s",
                new { id }
            );

            return RedirectToPage();
        }
    }
}
