using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class EmployeModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Employes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? EmployeId { get; set; }

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Prenom { get; set; }

        [BindProperty]
        public string Poste { get; set; }

        public EmployeModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Liste des employés
            var result = await session.RunAsync(@"
                MATCH (e:Employe)
                RETURN e.id AS id, e.nom AS nom, e.prenom AS prenom, e.poste AS poste
                ORDER BY e.nom
            ");

            await foreach (var record in result)
            {
                Employes.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Prenom = record["prenom"].As<string>(),
                    Poste = record["poste"].As<string>()
                });
            }

            // Charger un employé pour modification
            if (EmployeId.HasValue)
            {
                var r = await session.RunAsync(@"
                    MATCH (e:Employe {id:$id})
                    RETURN e.nom AS nom, e.prenom AS prenom, e.poste AS poste
                ", new { id = EmployeId.Value });

                var rec = await r.SingleAsync();
                Nom = rec["nom"].As<string>();
                Prenom = rec["prenom"].As<string>();
                Poste = rec["poste"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (e:Employe) RETURN max(e.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(@"
                CREATE (e:Employe {id:$id, nom:$nom, prenom:$prenom, poste:$poste})
            ", new { id = newId, nom = Nom, prenom = Prenom, poste = Poste });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!EmployeId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();
            await session.RunAsync(@"
                MATCH (e:Employe {id:$id})
                SET e.nom=$nom, e.prenom=$prenom, e.poste=$poste
            ", new { id = EmployeId.Value, nom = Nom, prenom = Prenom, poste = Poste });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (e:Employe {id:$id}) DETACH DELETE e", new { id });

            return RedirectToPage();
        }
    }
}
