using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasPracticass_6932077.Pages
{
    public class ClientesModel : PageModel
    {
        public List<string> LstClientes { get; set; }
        public void OnGet()
        {
            LstClientes = new List<string>
            {
                "Julian Hernandez",
                "Eileen Henriquez",
                "Javier Mineros",
                "Moises Peña",
                "Rene Garcia",
                "Valeria Vasquez",
                "Emely Melissa"
            };
        }
    }
}
