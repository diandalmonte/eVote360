using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Application.Dtos;
using eVote360.Application.Interfaces.Application;

namespace eVote360.Application.Interfaces
{
    public interface ICiudadanoService : IGenericService<CiudadanoDto>
    {
    }
}
