using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;

namespace eVote360.Domain.Interfaces
{
    public interface IPartidoPoliticoRepository : IGenericRepository<PartidoPolitico>
    {
        public Task<bool> SiglasExisten(string siglas);
    }
}
