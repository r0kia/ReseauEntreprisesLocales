using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Entreprise
{
    public class AnnonceModel : PageModel
    {
        private readonly IDriver _driver;

        [BindProperty(SupportsGet = true)]
        public int EntrepriseId { get; set; }

        [BindProperty]
        public string Titre { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty]
        public string EmailContact { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? AnnonceId { get; set; }

        public List<dynamic> Annonces { get; set; } = new();

        public AnnonceModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Toutes les annonces de l'entreprise
            var result = await session.RunAsync(
                @"MATCH (e:Entreprise {id:$entrepriseId})-[:PUBLIE]->(a:Annonce)
                  RETURN a.id AS id, a.titre AS titre, a.description AS description,
                         a.emailContact AS emailContact, a.datePublication AS datePublication",
                new { entrepriseId = EntrepriseId }
            );

            await foreach (var record in result)
            {
                Annonces.Add(new
                {
                    Id = record["id"].As<int>(),
                    Titre = record["titre"].As<string>(),
                    Description = record["description"].As<string>(),
                    EmailContact = record["emailContact"].As<string>(),
                    DatePublication = record["datePublication"].As<string>()
                });
            }

            // Si modification
            if (AnnonceId.HasValue)
            {
                var ann = await session.RunAsync(
                    @"MATCH (a:Annonce {id:$id})
                      RETURN a.titre AS titre, a.description AS description, a.emailContact AS emailContact",
                    new { id = AnnonceId.Value }
                );

                var r = await ann.SingleAsync();
                Titre = r["titre"].As<string>();
                Description = r["description"].As<string>();
                EmailContact = r["emailContact"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (a:Annonce) RETURN max(a.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(
                @"MATCH (e:Entreprise {id:$entrepriseId})
                  CREATE (a:Annonce {id:$id, titre:$titre, description:$desc, emailContact:$email, datePublication:date()})
                  CREATE (e)-[:PUBLIE]->(a)",
                new { entrepriseId = EntrepriseId, id = newId, titre = Titre, desc = Description, email = EmailContact }
            );

            return RedirectToPage(new { EntrepriseId });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!AnnonceId.HasValue) return RedirectToPage(new { EntrepriseId });

            await using var session = _driver.AsyncSession();
            await session.RunAsync(
                "MATCH (a:Annonce {id:$id}) SET a.titre=$titre, a.description=$desc, a.emailContact=$email",
                new { id = AnnonceId.Value, titre = Titre, desc = Description, email = EmailContact }
            );

            return RedirectToPage(new { EntrepriseId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (a:Annonce {id:$id}) DETACH DELETE a", new { id });
            return RedirectToPage(new { EntrepriseId });
        }
    }
}
