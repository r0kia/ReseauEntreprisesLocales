using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class AvisModel : PageModel
    {
        private readonly IDriver _driver;

        public List<dynamic> AvisList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? AvisId { get; set; }

        [BindProperty]
        public string Date { get; set; }

        [BindProperty]
        public int Note { get; set; }

        [BindProperty]
        public string Commentaire { get; set; }

        public AvisModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            // Récupérer tous les avis
            var result = await session.RunAsync(@"
                MATCH (a:Avis)
                RETURN a.id AS id, a.date AS date, a.note AS note, a.commentaire AS commentaire
                ORDER BY a.date
            ");

            await foreach (var record in result)
            {
                AvisList.Add(new
                {
                    Id = record["id"].As<int>(),
                    Date = record["date"].As<string>(),
                    Note = record["note"].As<int>(),
                    Commentaire = record["commentaire"].As<string>()
                });
            }

            // Charger un avis pour modification
            if (AvisId.HasValue)
            {
                var r = await session.RunAsync(@"
                    MATCH (a:Avis {id:$id})
                    RETURN a.date AS date, a.note AS note, a.commentaire AS commentaire
                ", new { id = AvisId.Value });

                var rec = await r.SingleAsync();
                Date = rec["date"].As<string>();
                Note = rec["note"].As<int>();
                Commentaire = rec["commentaire"].As<string>();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            await using var session = _driver.AsyncSession();

            var idResult = await session.RunAsync("MATCH (a:Avis) RETURN max(a.id) AS maxId");
            var maxIdRecord = await idResult.SingleAsync();
            int newId = maxIdRecord["maxId"].As<int>() + 1;

            await session.RunAsync(@"
                CREATE (a:Avis {id:$id, date:$date, note:$note, commentaire:$commentaire})
            ", new { id = newId, date = Date, note = Note, commentaire = Commentaire });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!AvisId.HasValue) return RedirectToPage();

            await using var session = _driver.AsyncSession();
            await session.RunAsync(@"
                MATCH (a:Avis {id:$id})
                SET a.date=$date, a.note=$note, a.commentaire=$commentaire
            ", new { id = AvisId.Value, date = Date, note = Note, commentaire = Commentaire });

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await using var session = _driver.AsyncSession();
            await session.RunAsync("MATCH (a:Avis {id:$id}) DETACH DELETE a", new { id });

            return RedirectToPage();
        }
    }
}
