using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos
{
    public class PartidoPoliticoDto
    {
        public required string Nombre { get; set; }
        public required string Siglas { get; set; }
        public required string LogoUrl { get; set; }
        public string? Descripcion { get; set; }
    }
}
