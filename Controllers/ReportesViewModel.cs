using System.Collections.Generic;

namespace PrimeVideo.Models
{
    public class DistribucionTipoDto
    {
        public string TipoContenido { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class ContenidoPorAnioDto
    {
        public int Anio { get; set; }
        public int Cantidad { get; set; }
    }

    public class ReportesViewModel
    {
        public List<DistribucionTipoDto> DistribucionPorTipo { get; set; } = new();
        public List<ContenidoPorAnioDto> TopAnios { get; set; } = new();
    }
}
