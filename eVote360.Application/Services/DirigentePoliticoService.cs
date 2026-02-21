using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using eVote360.Application.Dtos;
using eVote360.Domain.Interfaces;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using eVote360.Application.Interfaces.Application;

namespace eVote360.Application.Services
{
    public class DirigentePoliticoService : IDirigentePoliticoService
    {
        private readonly IGenericRepository<DirigentePolitico> _dirigenteRepo;
        private readonly IPartidoPoliticoRepository _partidoRepo;
        private readonly IMapper _mapper;

        public DirigentePoliticoService(IGenericRepository<DirigentePolitico> repo, IMapper mapper)
        {
            _dirigenteRepo = repo;
            _mapper = mapper;
        }

        public async Task AsignarPartido(string username, int partidoId)
        {
            PartidoPolitico? partido = await _partidoRepo.GetById(partidoId);
            DirigentePolitico dirigente = await _dirigenteRepo.GetAllQuery().FirstAsync(d => d.UsuarioId == username);

            if (partido != null && dirigente != null)
            {
                dirigente.Partido = partido;
                dirigente.PartidoPoliticoId = partido.Id;
                await _dirigenteRepo.UpdateAsync(dirigente.Id, dirigente);
            }
            else
            {
                throw new Exception($"Asignacion de partido a dirigente {username} no pudo ser realizada");
            }
        }

        public async Task DesvincularPartido(string username, int partidoId)
        {
            PartidoPolitico? partido = await _partidoRepo.GetById(partidoId);
            DirigentePolitico dirigente = await _dirigenteRepo.GetAllQuery().FirstAsync(d => d.UsuarioId == username);

            if (partido != null && dirigente != null)
            {
                dirigente.PartidoPoliticoId = null;
                dirigente.Partido = null;

                await _dirigenteRepo.UpdateAsync(dirigente.Id, dirigente);
            }
            else
            {
                throw new Exception($"Asignacion de partido a dirigente {username} no pudo ser realizada");
            }
            
        }

        public async Task<List<DirigenteDto>> MostrarDirigentesConPartido()
        {
            IQueryable<DirigentePolitico> queryDirigentes = _dirigenteRepo.GetAllQuery().Where(d => d.PartidoPoliticoId.HasValue) ;

            List<DirigenteDto> dirigentes = await queryDirigentes.ProjectTo<DirigenteDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dirigentes;
        }

        public async Task<List<DirigenteDto>> MostrarDirigentesSinPartido()
        {
            IQueryable<DirigentePolitico> queryDirigentes = _dirigenteRepo.GetAllQuery().Where(d => !d.PartidoPoliticoId.HasValue);

            List<DirigenteDto> dirigentes = await queryDirigentes.ProjectTo<DirigenteDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dirigentes;
        }
    }
}
