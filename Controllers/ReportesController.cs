using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Models;

namespace PrimeVideo.Controllers
{
    public class ReportesController : Controller
    {
        private readonly PrimevideoContext _context;

        public ReportesController(PrimevideoContext context)
        {
            _context = context;
        }

        // GET: Reportes
        public async Task<IActionResult> Index()
        {
            // Reporte A: Distribución del catálogo agrupada por tipo de contenido
            var reporteA = await _context.Contents
                .GroupBy(c => c.ContentType)
                .Select(g => new DistribucionTipoDto
                {
                    TipoContenido = g.Key ?? "Sin especificar",
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync();

            // Reporte B: Top 5 años con mayor cantidad de contenido (excluyendo nulos)
            var reporteB = await _context.Contents
                .Where(c => c.ReleaseYear != null)
                .GroupBy(c => c.ReleaseYear!.Value)
                .Select(g => new ContenidoPorAnioDto
                {
                    Anio = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .Take(5)
                .ToListAsync();

            var viewModel = new ReportesViewModel
            {
                DistribucionPorTipo = reporteA,
                TopAnios = reporteB
            };

            return View(viewModel);
        }
    }
}
