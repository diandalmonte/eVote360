using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos;
using eVote360.Application.Interfaces.Application;
using eVote360.Domain.Entities;
using eVote360.Domain.Exceptions;
using eVote360.Domain.Interfaces;

namespace eVote360.Application.Services.Crud
{
    public class PartidoPoliticoService : GenericService<PartidoPolitico, PartidoPoliticoDto>, IPartidoPoliticoService
    {
        private readonly IPartidoPoliticoRepository _repo;
        public PartidoPoliticoService(IPartidoPoliticoRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repo = repository;
        }

        public override async Task<PartidoPoliticoDto?> AddAsync(PartidoPoliticoDto dto)
        {

            if (await _repo.SiglasExisten(dto.Siglas))
            {
                throw new IdAlreadyExistingException("Siglas ya esta registrado. Verifique e intente de nuevo");
            }

            PartidoPolitico partido = _mapper.Map<PartidoPolitico>(dto);
            PartidoPolitico? returnPartido = await _repo.AddAsync(partido);
            if (returnPartido == null)
            {
                return null;
            }

            return _mapper.Map<PartidoPoliticoDto>(returnPartido);
        }
    }
}
