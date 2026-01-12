using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IDriver _driver;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Error { get; set; }

        public LoginModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                @"MATCH (u:User {email: $email})
                  OPTIONAL MATCH (u)-[:CORRESPOND_A]->(e:Entreprise)
                  OPTIONAL MATCH (u)-[:CORRESPOND_A]->(emp:Employe)
                  RETURN u.passwordHash AS password,
                         u.role AS role,
                         e.id AS entrepriseId,
                         emp.id AS employeId",
                new { email = Email }
            );

            if (!await result.FetchAsync())
            {
                Error = "Email incorrect";
                return Page();
            }

            var dbPassword = result.Current["password"].As<string>();
            var role = result.Current["role"].As<string>();

            int? entrepriseId = result.Current["entrepriseId"]?.As<int?>();
            int? employeId = result.Current["employeId"]?.As<int?>();

            if (Password != dbPassword)
            {
                Error = "Mot de passe incorrect";
                return Page();
            }

            // 🔐 Redirection selon le rôle
            return role switch
            {
                "CLIENT" => RedirectToPage("/Client/Dashboard"),
                "ENTREPRISE" => RedirectToPage("/Entreprise/Index", new { Id = entrepriseId }),

                "EMPLOYE" => RedirectToPage("/Employe/Dashboard", new { EmployeId = employeId }),
                "ADMIN" => RedirectToPage("/Admin/Dashboard"),
                _ => RedirectToPage("/HomePage/Index")
            };
        }
    }
}
