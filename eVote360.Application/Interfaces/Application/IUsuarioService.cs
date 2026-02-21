using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos;
using eVote360.Application.Dtos.Usuario;

namespace eVote360.Application.Interfaces.Application
{
    public interface IUsuarioService
    {
        public Task<CrearUsuarioDto?> AddAsync(CrearUsuarioDto entidad);
        public Task<List<UsuarioDto>> GetAll();
        public Task<CrearUsuarioDto?> UpdateAsync(CrearUsuarioDto entidad, int id);
        public Task<UsuarioDto?> GetById(int id);
    }
}
