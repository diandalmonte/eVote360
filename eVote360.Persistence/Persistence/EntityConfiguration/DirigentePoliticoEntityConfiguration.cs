using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eVote360.Infraestructure.Persistence.EntityConfiguration
{
    public class DirigentePoliticoEntityConfiguration
    {
        public void Configure(EntityTypeBuilder<DirigentePolitico> builder)
        {
            builder.ToTable("DirigentesPoliticos");
            builder.HasKey(x => x.Id);

            #region PropertyConfigurations
            builder.HasIndex(x => x.UsuarioId).IsUnique();
            #endregion
        }
    }
}
