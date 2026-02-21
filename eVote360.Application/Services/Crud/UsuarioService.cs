using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos;
using eVote360.Application.Dtos.Usuario;
using eVote360.Application.Helpers;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using eVote360.Domain.Exceptions;
using eVote360.Domain.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Application.Interfaces.Application;

namespace eVote360.Application.Services.Crud
{
    public class UsuarioService : IUsuarioService
    {

        private readonly IUsuarioRepository _repo;
        private readonly IGenericRepository<DirigentePolitico> _dirigentePoliticoRepo;

        private readonly IMappper _mapper;

        public UsuarioService(IUsuarioRepository repository, IMapper mapper)
        {
            _repo = repository;
            _mapper = mapper;
        }



        public async Task<UsuarioDto?> AddAsync(CrearUsuarioDto dto)
        {

            if (!await _repo.UsernameExiste(dto.UserName)) 
            {           
                throw new IdAlreadyExistingException("Username ya esta registrado. Verifique e intente de nuevo");
            }

            dto.Password = PasswordEncryption.ComputeSha256Hash(dto.Password); //Se encripta la contraseña antes de guardarla en BD

            UsuarioBase usuario = _mapper.Map<UsuarioBase>(dto);


            if (usuario.Rol == (int)RolUsuario.DirigentePolitico)
            {
                await _dirigentePoliticoRepo.AddAsync(new DirigentePolitico
                {
                    UsuarioId = usuario.UserName,
                    Usuario = usuario
                });
            }


            UsuarioBase? returnUsuario = await _repo.AddAsync(usuario);
            if (returnUsuario == null)
            {
                return null;
            }


            return _mapper.Map<UsuarioDto>(returnUsuario);
        }


        public async Task<CrearUsuarioDto?> UpdateAsync(CrearUsuarioDto dto, int id)
        {
            try
            {
                UsuarioBase entity = _mapper.Map<UsuarioBase>(dto);
                UsuarioBase? returnEntity = await _repo.UpdateAsync(id, entity);
                if (returnEntity == null)
                {
                    return null;
                }

                return _mapper.Map<CrearUsuarioDto>(returnEntity);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<UsuarioDto?> GetById(int id)
        {
            try
            {
                var entity = await _repo.GetById(id);
                if (entity == null)
                {
                    return null;
                }

                UsuarioDto dto = _mapper.Map<UsuarioDto>(entity);
                return dto;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<UsuarioDto>> GetAll()
        {
            try
            {
                var listEntities = await _repo.GetAllList();
                var listEntityDtos = _mapper.Map<List<UsuarioDto>>(listEntities);

                return listEntityDtos;
            }
            catch (Exception)
            {
                return [];
            }
        }
    }
}
