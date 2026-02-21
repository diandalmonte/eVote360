using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities.Usuarios;

namespace eVote360.Domain.Interfaces
{
    public interface IUsuarioRepository : IGenericRepository<UsuarioBase>
    {
        public Task<bool> UsernameExiste(string username);
    }
}
