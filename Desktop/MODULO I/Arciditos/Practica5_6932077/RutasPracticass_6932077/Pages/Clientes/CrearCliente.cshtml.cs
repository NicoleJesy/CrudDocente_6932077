using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RutasPracticass_6932077.Data;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Pages.Clientes
{
    public class CrearClienteModel : PageModel
    {
        private readonly RutasPracticass_6932077.Data.RutasPracticass_6932077Context _context;

        public CrearClienteModel(RutasPracticass_6932077.Data.RutasPracticass_6932077Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Cliente.Add(Cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
