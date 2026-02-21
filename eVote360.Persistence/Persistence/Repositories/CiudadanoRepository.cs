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
    public class CiudadanoRepository : GenericRepository<Ciudadano>, ICiudadanoRepository
    {
        private readonly eVote360Context _context;

        public CiudadanoRepository(eVote360Context context) : base(context)
        {
            _context = context;
        }

        async Task<bool> ICiudadanoRepository.IdentificacionExiste(string id)
        {
            return await _context.Set<Ciudadano>()
                .AnyAsync(c => c.NumeroIdentidad == id);
        }
    }
}
