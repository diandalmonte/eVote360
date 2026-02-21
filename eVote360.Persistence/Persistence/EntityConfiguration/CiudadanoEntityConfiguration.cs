using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eVote360.Infraestructure.Persistence.EntityConfiguration
{
    public class CiudadanoEntityConfiguration : IEntityTypeConfiguration<Ciudadano>
    {
        public void Configure(EntityTypeBuilder<Ciudadano> builder)
        {
            builder.ToTable("Ciudadanos");
            builder.HasKey(x => x.NumeroIdentidad);

            #region Property Configurations
            builder.HasIndex(x => x.NumeroIdentidad).IsUnique();
            builder.Property(x => x.Nombre).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Apellido).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(128);
            #endregion

            #region Relationships
            #endregion
        }
    }
}