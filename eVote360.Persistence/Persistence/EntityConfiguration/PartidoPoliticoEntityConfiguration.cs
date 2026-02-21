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
    public class PartidoPoliticoEntityConfiguration : IEntityTypeConfiguration<PartidoPolitico>
    {
        public void Configure(EntityTypeBuilder<PartidoPolitico> builder)
        {
            builder.ToTable("PartidosPoliticos");
            builder.HasKey(x => x.Id);

            #region Property Configurations
            builder.HasIndex(x => x.Siglas).IsUnique();
            builder.Property(x => x.Nombre).IsRequired().HasMaxLength(200);
            builder.Property(x => x.LogoUrl).IsRequired();
            builder.Property(x => x.Descripcion).HasMaxLength(512);
            #endregion

            #region Relationships

            #endregion
        }
    }
}
