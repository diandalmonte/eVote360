using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using eVote360.Domain.ValueObjects;
using eVote360.Infraestructure.Persistence.Contexts;

namespace eVote360.Infraestructure.Persistence.Repositories
{
    public class EleccionRepository : IEleccionRepository
    {
        private readonly eVote360Context _context;
        public EleccionRepository(eVote360Context context)
        {
            _context = context;
        }

        public Task End(int id, ResumenResultadoCandidato resultadosCandidatos)
        {
            throw new NotImplementedException();
        }

        public Task<List<Eleccion>> GetAllWithInclude()
        {
            throw new NotImplementedException();
        }

        public Task Iniate(Eleccion eleccion)
        {
            throw new NotImplementedException();
        }
    }
}
