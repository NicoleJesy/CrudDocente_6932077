using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasPracticass_6932077.Pages.Empleados
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Nombre { get; set; }
        public void OnGet()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                Nombre = "Empleado1";
            }

        }
    }
}
