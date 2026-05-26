using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RutasPracticass_6932077.Data;
using RutasPracticass_6932077.Models;

namespace RutasPracticass_6932077.Pages.EmpleadosDevelopers
{
    public class IndexModel : PageModel
    {
        private readonly RutasPracticass_6932077.Data.RutasPracticass_6932077Context _context;

        public IndexModel(RutasPracticass_6932077.Data.RutasPracticass_6932077Context context)
        {
            _context = context;
        }

        public IList<EmpleadoDeveloper> EmpleadoDeveloper { get;set; } = default!;

        public async Task OnGetAsync()
        {
            EmpleadoDeveloper = await _context.EmpleadoDeveloper.ToListAsync();
        }
    }
}
