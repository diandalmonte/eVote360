using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using eVote360.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace eVote360.Infraestructure.Persistence.Repositories
{
    public class PartidoPoliticoRepository : GenericRepository<PartidoPolitico>, IPartidoPoliticoRepository
    {
        private readonly eVote360Context _context;
        public PartidoPoliticoRepository(eVote360Context context) : base(context)
        {
            _context = context;
        }
        public async Task<bool> SiglasExisten(string siglas)
        {
            return await _context.Set<PartidoPolitico>()
                .AnyAsync(p => p.Siglas == siglas);
        }
    }
}
