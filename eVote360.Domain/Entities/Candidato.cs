using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Candidato : EntidadBase
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string FotoPerfilUrl { get; set; }
        public bool IsActivo { get; set; } = true;

        public int PartidoPoliticoId { get; set; }
        public PartidoPolitico Partido { get; set; }

        public ICollection<PuestoElectivo> Puestos { get; set; }
    }
}
