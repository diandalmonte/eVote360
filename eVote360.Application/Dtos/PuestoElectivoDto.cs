using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos
{
    public class PuestoElectivoDto
    {
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public bool IsActivo { get; set; } = true;
    }
}
