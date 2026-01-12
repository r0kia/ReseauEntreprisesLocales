using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;
using System.Security.Cryptography;
using System.Text;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class UtilisateurModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> Users { get; set; } = new();

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Role { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? UserId { get; set; }

        public UtilisateurModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync("MATCH (u:User) RETURN u.id AS id, u.email AS email, u.role AS role ORDER BY u.id");
            await foreach (var record in result)
            {
                Users.Add(new
                {
                    Id = record["id"].As<int>(),
                    Email = record["email"].As<string>(),
                    Role = record["role"].As<string>()
                });
            }

            if (UserId.HasValue)
            {
                var r = await session.RunAsync("MATCH (u:User {id:$id}) RETURN u.email AS email, u.role AS role",
                    new { id = UserId.Value });
                var rec = await r.SingleAsync();
                Email = rec["email"].As<string>();
                Role = rec["role"].As<string>();
            }
        }

        // 🔹 Créer un utilisateur
        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            // Auto-incrément ID
            var idResult = await session.RunAsync("MATCH (u:User) RETURN max(u.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            string hashedPassword = HashPassword(Password);

            await session.RunAsync(
                "CREATE (u:User {id:$id, email:$email, role:$role, passwordHash:$pwd})",
                new { id = newId, email = Email, role = Role, pwd = hashedPassword });

            return RedirectToPage();
        }

        // 🔹 Modifier un utilisateur
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!UserId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();

            if (!string.IsNullOrEmpty(Password))
            {
                string hashed = HashPassword(Password);
                await session.RunAsync(
                    "MATCH (u:User {id:$id}) SET u.email=$email, u.role=$role, u.passwordHash=$pwd",
                    new { id = UserId.Value, email = Email, role = Role, pwd = hashed });
            }
            else
            {
                await session.RunAsync(
                    "MATCH (u:User {id:$id}) SET u.email=$email, u.role=$role",
                    new { id = UserId.Value, email = Email, role = Role });
            }

            return RedirectToPage();
        }

        // 🔹 Supprimer un utilisateur
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (u:User {id:$id}) DETACH DELETE u", new { id });
            return RedirectToPage();
        }

        // 🔹 Hashage simple du mot de passe (SHA256)
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
