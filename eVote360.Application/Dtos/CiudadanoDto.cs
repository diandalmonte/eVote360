using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos
{
    public class CiudadanoDto
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string Email { get; set; }
        public required string NumeroIdentidad { get; set; }
        public required bool IsActivo { get; set; } = true;
    }
}
