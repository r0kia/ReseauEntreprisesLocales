using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Client
{
    public class DashboardModel : PageModel
    {
        private readonly IDriver _driver;

        public List<string> Entreprises { get; set; } = new();
        public List<string> Services { get; set; } = new();

        public DashboardModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Entreprises
            var entreprisesResult = await session.RunAsync(
                "MATCH (e:Entreprise) RETURN e.name AS name LIMIT 6"
            );

            await foreach (var record in entreprisesResult)
                Entreprises.Add(record["name"].As<string>());

            // Services
            var servicesResult = await session.RunAsync(
                "MATCH (s:Service) RETURN s.name AS name LIMIT 8"
            );

            await foreach (var record in servicesResult)
                Services.Add(record["name"].As<string>());
        }
    }
}
