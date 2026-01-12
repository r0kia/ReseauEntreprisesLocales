using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Entreprise
{
    public class EmployesModel : PageModel
    {
        private readonly IDriver _driver;

        [BindProperty(SupportsGet = true)]
        public int EntrepriseId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? EmployeId { get; set; }

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Prenom { get; set; }

        [BindProperty]
        public string Poste { get; set; }

        public List<dynamic> Employes { get; set; } = new();

        public EmployesModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Récupérer tous les employés liés à l'entreprise
            var result = await session.RunAsync(
                "MATCH (e:Entreprise {id:$entrepriseId})<-[:TRAVAILLE_DANS]-(emp:Employe) " +
                "RETURN emp.id AS id, emp.nom AS nom, emp.prenom AS prenom, emp.poste AS poste",
                new { entrepriseId = EntrepriseId }
            );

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

            // 🔹 Si modification, remplir le formulaire avec les valeurs existantes
            if (EmployeId.HasValue)
            {
                var empResult = await session.RunAsync(
                    "MATCH (emp:Employe {id:$id}) RETURN emp.nom AS nom, emp.prenom AS prenom, emp.poste AS poste",
                    new { id = EmployeId.Value }
                );

                var record = await empResult.SingleAsync();
                Nom = record["nom"].As<string>();
                Prenom = record["prenom"].As<string>();
                Poste = record["poste"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            // 🔹 Générer un nouvel ID simple
            var idResult = await session.RunAsync("MATCH (emp:Employe) RETURN max(emp.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            // 🔹 Créer l'employé et le relier à l'entreprise
            await session.RunAsync(
                "MATCH (e:Entreprise {id:$entrepriseId}) " +
                "CREATE (emp:Employe {id:$id, nom:$nom, prenom:$prenom, poste:$poste}) " +
                "CREATE (emp)-[:TRAVAILLE_DANS]->(e)",
                new { entrepriseId = EntrepriseId, id = newId, nom = Nom, prenom = Prenom, poste = Poste }
            );

            return RedirectToPage(new { EntrepriseId });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!EmployeId.HasValue) return RedirectToPage(new { EntrepriseId });

            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (emp:Employe {id:$id}) SET emp.nom=$nom, emp.prenom=$prenom, emp.poste=$poste",
                new { id = EmployeId.Value, nom = Nom, prenom = Prenom, poste = Poste }
            );

            return RedirectToPage(new { EntrepriseId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();

            await session.RunAsync(
                "MATCH (emp:Employe {id:$id}) DETACH DELETE emp",
                new { id }
            );

            return RedirectToPage(new { EntrepriseId });
        }
    }
}
