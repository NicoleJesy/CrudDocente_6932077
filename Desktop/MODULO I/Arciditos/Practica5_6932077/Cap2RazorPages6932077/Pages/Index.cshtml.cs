using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap2RazorPages6932077.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        public string visitante { get; set; }
        public string Fecha { get; set; }
        public List<string> Visitantes = new List<string>();
        public DateTime FechadeCreacion { get; set; }
        public DateTime FechaActual { get; set; }
        public int DiasCreacion { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        public void OnGet()
        {
            visitante = "Arcides";
            Fecha = DateTime.Now.ToString("dd/MM/yyyy");
            Visitantes.Add("Eileen");
            Visitantes.Add("Valeria");
            Visitantes.Add("Javier");
            Visitantes.Add("Alecs");

            FechadeCreacion = new DateTime(2026, 5, 23); 
            FechaActual = DateTime.Today;
            DiasCreacion = (FechaActual - FechadeCreacion).Days;
        }
    }
}
