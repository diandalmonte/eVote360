using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.ValueObjects;

namespace eVote360.Domain.Entities
{
    public class Eleccion : EntidadBase
    {
        public required string Nombre { get; set; }
        public required DateTime Fecha { get; set; }
        public int CantidadPartidos { get; set; }
        public int CantidadPuestos { get; set; }
        public required bool EnCurso { get; set; }

        //Navigation Property
        public List<Voto> Votos { get; set; } = new();
    }
}
