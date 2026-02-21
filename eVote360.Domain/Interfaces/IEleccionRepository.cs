using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.ValueObjects;

namespace eVote360.Domain.Interfaces
{
    public interface IEleccionRepository
    {
        public Task Iniate(Eleccion eleccion);
        public Task<List<Eleccion>> GetAllWithInclude();
        public Task End(int id, ResumenResultadoCandidato resultadosCandidatos);
    }
}
