using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Alianza : EntidadBase
    {
        public required int PartidoSolicitanteId { get; set; }
        public PartidoPolitico? PartidoSolicitante { get; set; }
        public required int PartidoReceptorId { get; set; }
        public PartidoPolitico? PartidoReceptor { get; set; }
        public required DateTime FechaSolicitud { get; set; }
        public bool IsActiva { get; set; }
    }
}
