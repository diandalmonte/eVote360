using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;

namespace eVote360.Application.Dtos
{
    public class DirigenteDto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public string? UserName { get; set; }
        public int? PartidoPoliticoId { get; set; }
        public PartidoPolitico? Partido { get; set; }
    }
}
