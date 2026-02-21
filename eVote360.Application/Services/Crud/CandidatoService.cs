using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using eVote360.Application.Dtos;
using eVote360.Application.Interfaces;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using eVote360.Domain.Interfaces;
using System.Linq;

namespace eVote360.Application.Services.Crud
{
    public class CandidatoService : GenericService<Candidato, CandidatoDto>, ICandidatoService
    {
        private readonly IGenericRepository<Candidato> _candidatoRepo;
        private readonly IGenericRepository<PuestoElectivo> _puestoRepo;
        private readonly IMapper _mapper;

        public CandidatoService(IGenericRepository<Candidato> candidatoRepo,
                                IGenericRepository<PuestoElectivo> puestoRepo, IMapper mapper) : base(candidatoRepo, mapper)
        {
            _candidatoRepo = candidatoRepo;
            _puestoRepo = puestoRepo;
            _mapper = mapper;
        }

        public async Task AsignarPuesto(int idCandidato, int idPuesto)
        {
            Candidato? candidato = await _candidatoRepo.GetById(idCandidato);
            PuestoElectivo? puesto = await _puestoRepo.GetById(idPuesto);

            if (candidato != null && puesto != null)
            {
                candidato.Puestos.Add(puesto);
                await _candidatoRepo.UpdateAsync(candidato.Id, candidato);
            }
            else
            {
                throw new Exception($"Asignacion de puesto a candidato no pudo realizarse");
            }
        }

        public async Task DesvincularPuesto(int idCandidato, int idPuesto)
        {
            Candidato? candidato = await _candidatoRepo.GetById(idCandidato);
            PuestoElectivo? puesto = await _puestoRepo.GetById(idPuesto);

            if (candidato != null && puesto != null)
            {
                candidato.Puestos. Remove(puesto);
                await _candidatoRepo.UpdateAsync(candidato.Id, candidato);
            }
            else
            {
                throw new Exception($"Asignacion de puesto a candidato no pudo realizarse");
            }
        }
    }
}
