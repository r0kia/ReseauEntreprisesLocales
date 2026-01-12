using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ReseauEntreprisesLocales.Pages.Contact
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Nom { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Message { get; set; }

        public string SuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            // 👉 Pour l’instant on ne fait qu’un traitement simple
            // Plus tard : email, sauvegarde Neo4j, notification admin, etc.

            SuccessMessage = "Merci pour votre message ! Nous vous répondrons bientôt.";
        }
    }
}
