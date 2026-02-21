using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using eVote360.Domain.Interfaces;
using eVote360.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace eVote360.Infraestructure.Persistence.Repositories
{
    public class UsuarioRepository : GenericRepository<UsuarioBase>, IUsuarioRepository
    {
        private readonly eVote360Context _context;
        public UsuarioRepository(eVote360Context context) : base(context)
        {
            _context = context;
        }
        public async Task<bool> UsernameExiste(string username)
        {
            return await _context.Set<UsuarioBase>()
                .AnyAsync(c => c.UserName == username);
        }
    }
}
