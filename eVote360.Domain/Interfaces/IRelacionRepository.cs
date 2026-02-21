using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Interfaces
{
    public interface IRelacionRepository<TEntity1, TEntity2> //WARNING para despues: Is this class necessary?
        where TEntity1 : class
        where TEntity2 : class 
    {
        public Task CreateRelation(TEntity1 entidadBase, TEntity2 entidadAsociada);
        public Task<List<>>
        public Task BreakRelation(int idBase, int idAsociado);
    }
}
