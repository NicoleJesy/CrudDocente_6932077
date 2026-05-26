using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Pages.Empleados
{
    public class AgregarEmpleadoModel : PageModel
    {
        [BindProperty]
        public Empleado Empleado { get; set; }
        public IActionResult OnPost()
        {
            return RedirectToPage("/Empleados/Index", new { Empleado.Nombre });
        }
        public void OnGet()
        {
        }
    }
}
