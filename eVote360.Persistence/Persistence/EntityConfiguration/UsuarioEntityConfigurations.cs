using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using eVote360.Domain.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eVote360.Infraestructure.Persistence.EntityConfiguration
{
    public class UsuarioEntityConfigurations : IEntityTypeConfiguration<UsuarioBase>
    {
        public void Configure(EntityTypeBuilder<UsuarioBase> builder)
        {
            builder.ToTable("Usuarios");
            builder.HasKey(x => x.UserName);

            #region Property Configurations
            builder.Property(x => x.UserName).HasMaxLength(50);
            builder.Property(x => x.Nombre).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Apellido).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(128);
            builder.Property(x => x.HashedPassword).IsRequired();
            #endregion

            #region Relationships

            #endregion
        }
    }
}
