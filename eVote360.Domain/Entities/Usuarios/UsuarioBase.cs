using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Common.Enums;

namespace eVote360.Domain.Entities.Usuarios
{
    public class UsuarioBase
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string HashedPassword {get; set;}
        public required virtual int Rol { get; set; } //Administrador o DirigentePolitco
    }
}
