using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class EntrepriseModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Entreprises { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? EntrepriseId { get; set; }

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty]
        public string Telephone { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string DateCreation { get; set; }

        public EntrepriseModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Liste des entreprises
            var result = await session.RunAsync(@"
                MATCH (e:Entreprise)
                RETURN e.id AS id, e.nom AS nom, e.description AS description, e.telephone AS telephone, e.email AS email, e.date_creation AS date_creation
                ORDER BY e.nom
            ");

            await foreach (var record in result)
            {
                Entreprises.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Description = record["description"].As<string>(),
                    Telephone = record["telephone"].As<string>(),
                    Email = record["email"].As<string>(),
                    DateCreation = record["date_creation"].As<string>()
                });
            }

            // Charger une entreprise pour modification
            if (EntrepriseId.HasValue)
            {
                var r = await session.RunAsync(@"
                    MATCH (e:Entreprise {id:$id})
                    RETURN e.nom AS nom, e.description AS description, e.telephone AS telephone, e.email AS email, e.date_creation AS date_creation
                ", new { id = EntrepriseId.Value });

                var rec = await r.SingleAsync();
                Nom = rec["nom"].As<string>();
                Description = rec["description"].As<string>();
                Telephone = rec["telephone"].As<string>();
                Email = rec["email"].As<string>();
                DateCreation = rec["date_creation"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (e:Entreprise) RETURN max(e.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(@"
                CREATE (e:Entreprise {id:$id, nom:$nom, description:$desc, telephone:$tel, email:$email, date_creation:$date})
            ", new { id = newId, nom = Nom, desc = Description, tel = Telephone, email = Email, date = DateCreation });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!EntrepriseId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();
            await session.RunAsync(@"
                MATCH (e:Entreprise {id:$id})
                SET e.nom=$nom, e.description=$desc, e.telephone=$tel, e.email=$email, e.date_creation=$date
            ", new { id = EntrepriseId.Value, nom = Nom, desc = Description, tel = Telephone, email = Email, date = DateCreation });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (e:Entreprise {id:$id}) DETACH DELETE e", new { id });

            return RedirectToPage();
        }
    }
}
