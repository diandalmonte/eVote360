using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos;
using eVote360.Application.Interfaces.Application;

namespace eVote360.Application.Interfaces
{
    public interface ICandidatoService : IGenericService<CandidatoDto>
    {
        public Task AsignarPuesto(int idCandidato, int idPuesto);

        public Task esvincularPuesto(int idCandidato, int idPuesto);
    }
}
