using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities.Usuarios
{
    public class DirigentePolitico : EntidadBase
    {
        public required string UsuarioId { get; set; } //Relacion al usuario que tiene el rol de Dirigente politico
        public UsuarioBase? Usuario { get; set; }


        public int? PartidoPoliticoId { get; set; }
        public PartidoPolitico? Partido { get; set; }


    }
}
