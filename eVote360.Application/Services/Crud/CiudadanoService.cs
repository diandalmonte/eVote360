using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Application.Dtos;
using eVote360.Domain.Interfaces;
using System.Reflection.Metadata;
using eVote360.Domain.Exceptions;
using eVote360.Application.Interfaces;

namespace eVote360.Application.Services.Crud
{
    public class CiudadanoService : GenericService<Ciudadano, CiudadanoDto>, ICiudadanoService
    {
        private readonly ICiudadanoRepository _repo;
        public CiudadanoService(ICiudadanoRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repo = repository;
        }

        public override async Task<CiudadanoDto?> AddAsync(CiudadanoDto dto)
        {

            if (!await _repo.IdentificacionExiste(dto.NumeroIdentidad))
            {
                throw new IdAlreadyExistingException("Numero de identificacion ya esta registrado. Verifique e intente de nuevo");
            }
            Ciudadano ciudadano = _mapper.Map<Ciudadano>(dto);
            Ciudadano?  returnCiudadano = await _repo.AddAsync(ciudadano);
            if (returnCiudadano == null)
            {
                return null;
            }


            return _mapper.Map<CiudadanoDto>(returnCiudadano);
        }
    }
}
