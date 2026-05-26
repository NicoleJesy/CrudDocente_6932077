using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasPracticass_6932077.Pages.Empleados
{
    public class contabilidadModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int id { get; set; }
        public void OnGet()
        {
            if (id == 0)
            {
                id = 1;
            }
        }
    }
}
