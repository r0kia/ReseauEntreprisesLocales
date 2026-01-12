using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class ClientModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Clients { get; set; } = new();

        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Prenom { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Telephone { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? ClientId { get; set; }

        public ClientModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                "MATCH (c:Client) RETURN c.id AS id, c.nom AS nom, c.prenom AS prenom, c.email AS email, c.telephone AS telephone ORDER BY c.id"
            );

            await foreach (var record in result)
            {
                Clients.Add(new
                {
                    Id = record["id"].As<int>(),
                    Nom = record["nom"].As<string>(),
                    Prenom = record["prenom"].As<string>(),
                    Email = record["email"].As<string>(),
                    Telephone = record["telephone"].As<string>()
                });
            }

            if (ClientId.HasValue)
            {
                var r = await session.RunAsync(
                    "MATCH (c:Client {id:$id}) RETURN c.nom AS nom, c.prenom AS prenom, c.email AS email, c.telephone AS telephone",
                    new { id = ClientId.Value }
                );
                var rec = await r.SingleAsync();
                Nom = rec["nom"].As<string>();
                Prenom = rec["prenom"].As<string>();
                Email = rec["email"].As<string>();
                Telephone = rec["telephone"].As<string>();
            }
        }

        // 🔹 Créer un client
        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (c:Client) RETURN max(c.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(
                "CREATE (c:Client {id:$id, nom:$nom, prenom:$prenom, email:$email, telephone:$telephone})",
                new { id = newId, nom = Nom, prenom = Prenom, email = Email, telephone = Telephone }
            );

            return RedirectToPage();
        }

        // 🔹 Modifier un client
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ClientId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();
            await session.RunAsync(
                "MATCH (c:Client {id:$id}) SET c.nom=$nom, c.prenom=$prenom, c.email=$email, c.telephone=$telephone",
                new { id = ClientId.Value, nom = Nom, prenom = Prenom, email = Email, telephone = Telephone }
            );

            return RedirectToPage();
        }

        // 🔹 Supprimer un client
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (c:Client {id:$id}) DETACH DELETE c", new { id });
            return RedirectToPage();
        }
    }
}
