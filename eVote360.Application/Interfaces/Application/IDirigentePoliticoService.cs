using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities.Usuarios;
using eVote360.Application.Dtos;

namespace eVote360.Application.Interfaces.Application
{
    public interface IDirigentePoliticoService
    {
        public Task AsignarPartido(string username, int PartidoId);
        public Task<List<DirigenteDto> MostrarDirigentesConPartido();
        public Task<List<DirigenteDto> MostrarDirigentesSinPartido();
        public Task DesvincularPartido(string username, int PartidoId);
    }
}
