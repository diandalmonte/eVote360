using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces.Application
{
    public interface IGenericService<DtoModel> where DtoModel : class
    {
 
        public Task<DtoModel?> AddAsync(DtoModel entidad);
        public Task<List<DtoModel>> GetAll();
        public Task<DtoModel?> UpdateAsync(DtoModel entidad, int id);
        public Task<DtoModel?> GetById(int id);
        public Task<bool> ChangeStatusAsync(int id);
    }
}