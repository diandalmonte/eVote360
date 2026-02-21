using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;

namespace eVote360.Application.Dtos
{
    public class CandidatoDto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string FotoPerfilUrl { get; set; }
        public bool IsActivo { get; set; } = true;

        public int PartidoPoliticoId { get; set; }

        public ICollection<PuestoElectivo> Puestos { get; set; }
    }
}
