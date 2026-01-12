using Microsoft.AspNetCore.Mvc.RazorPages;
using Neo4j.Driver;

namespace ReseauEntreprisesLocales.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IDriver _driver;

        public int NbUsers { get; set; }
        public int NbEntreprises { get; set; }
        public int NbClients { get; set; }
        public int NbEmployes { get; set; }
        public int NbServices { get; set; }
        public int NbSecteurs { get; set; }
        public int NbProjets { get; set; }   // ✅ ajouté
        public int NbZones { get; set; }     // ✅ ajouté
        public int NbAnnonces { get; set; }
        public int NbAvis { get; set; }

        public DashboardModel(IDriver driver)
        {
            _driver = driver;
        }

        public async Task OnGetAsync()
        {
            await using var session = _driver.AsyncSession();

            NbUsers = await CountAsync(session, "MATCH (u:User) RETURN count(u) AS nb");
            NbEntreprises = await CountAsync(session, "MATCH (e:Entreprise) RETURN count(e) AS nb");
            NbClients = await CountAsync(session, "MATCH (c:Client) RETURN count(c) AS nb");
            NbEmployes = await CountAsync(session, "MATCH (e:Employe) RETURN count(e) AS nb");
            NbServices = await CountAsync(session, "MATCH (s:Service) RETURN count(s) AS nb");
            NbSecteurs = await CountAsync(session, "MATCH (s:Secteur) RETURN count(s) AS nb");
            NbProjets = await CountAsync(session, "MATCH (p:Projet) RETURN count(p) AS nb");
            NbZones = await CountAsync(session, "MATCH (z:Zone) RETURN count(z) AS nb");
            NbAnnonces = await CountAsync(session, "MATCH (a:Annonce) RETURN count(a) AS nb");
            NbAvis = await CountAsync(session, "MATCH (:Client)-[:LAISSE_AVIS]->(:Entreprise) RETURN count(*) AS nb");
        }

        private static async Task<int> CountAsync(IAsyncSession session, string cypher)
        {
            var result = await session.RunAsync(cypher);
            var record = await result.SingleAsync();
            return record["nb"].As<int>();
        }
    }
}
