using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Employe
{
    public class DashboardModel : PageModel
    {
        private readonly IDriver _driver;

        public int NbProjets { get; set; }
        public int NbServices { get; set; }
        public int NbNotifications { get; set; } = 0; // Placeholder, tu peux lier aux notifications plus tard

        [BindProperty(SupportsGet = true)]
        public string EmployeId { get; set; }

        public DashboardModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            if (string.IsNullOrEmpty(EmployeId))
                return;

            await using var session = _driver.AsyncSession();

            // Nb projets assignés
            var resultProjets = await session.RunAsync(
                "MATCH (e:Employe {id:$id})-[:PARTICIPE_A]->(p:Projet) RETURN count(p) AS nb",
                new { id = EmployeId }
            );
            NbProjets = (await resultProjets.SingleAsync())["nb"].As<int>();

            // Nb services assignés
            var resultServices = await session.RunAsync(
                "MATCH (e:Employe {id:$id})-[:TRAVAILLE_DANS]->(s:Service) RETURN count(s) AS nb",
                new { id = EmployeId }
            );
            NbServices = (await resultServices.SingleAsync())["nb"].As<int>();
        }
    }
}
