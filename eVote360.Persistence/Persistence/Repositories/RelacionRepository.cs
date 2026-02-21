using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Interfaces;

namespace eVote360.Infraestructure.Persistence.Repositories
{
    public class RelacionRepository<TEntity1, TEntity2> : IRelacionRepository<TEntity1, TEntity2>
        where TEntity1 : class
        where TEntity2 : class
    {
        public Task CreateRelation(TEntity1 entidadBase, TEntity2 entidadAsociada)
        {
            throw new NotImplementedException();
        }
        public Task BreakRelation(int idBase, int idAsociado)
        {
            throw new NotImplementedException();
        }
    }
}
