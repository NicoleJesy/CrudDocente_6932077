using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RutasPracticass_6932077.Data;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Pages.EmpleadosContables
{
    public class CrearEmpleadoContableModel : PageModel
    {
        private readonly RutasPracticass_6932077.Data.RutasPracticass_6932077Context _context;

        public CrearEmpleadoContableModel(RutasPracticass_6932077.Data.RutasPracticass_6932077Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public EmpleadoContable EmpleadoContable { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.EmpleadoContable.Add(EmpleadoContable);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
