using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces.Infraestructure
{
    public interface IOcrService
    {
        public Task<string> AnalizarDocumento(Stream streamImagen, string language = "spa")
    }
}
