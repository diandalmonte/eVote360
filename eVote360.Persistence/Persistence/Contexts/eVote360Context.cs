using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace eVote360.Infraestructure.Persistence.Contexts
{
    public class eVote360Context :DbContext
    {
        public eVote360Context(DbContextOptions<eVote360Context> options) : base(options) { }

        public DbSet<Ciudadano> Usuarios { get; set; }
        public DbSet<Candidato> Candidatos { get; set; }
        public DbSet<Eleccion> Elecciones { get; set; }
        public DbSet<PartidoPolitico> PartidosPoliticos { get; set; }
        public DbSet<PuestoElectivo> PuestosElectivos { get; set; }
        public DbSet<UsuarioBase> UsuariosBase { get; set; }
        public DbSet<DirigentePolitico> DirigentesPoliticos { get; set; }
        public DbSet<Voto> Votos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration
        }
    }
}
