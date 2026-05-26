using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RutasPracticass_6932077.Data;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Pages.Empleados
{
    public class CrearEmpleadosModel : PageModel
    {
        private readonly RutasPracticass_6932077.Data.RutasPracticass_6932077Context _context;

        public CrearEmpleadosModel(RutasPracticass_6932077.Data.RutasPracticass_6932077Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Empleado Empleado { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Empleado.Add(Empleado);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
