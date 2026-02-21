using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using eVote360.Application.Interfaces.Infraestructure;

namespace eVote360.Application.Helpers
{
    public class DocumentValidationService
    {
        private readonly IOcrService _ocrService;
        public DocumentValidationService(IOcrService ocrService)
        {
            _ocrService = ocrService;
        }
        public async Task<bool> Validate(Stream imagen, string numeroId)
        {
            string textoExtraido = await _ocrService.AnalizarDocumento(imagen, "spa"); 

            string numeroIdLimpio = numeroId.Replace("-", "").Replace(" ", "").Trim(); //Se deja el string con solo los numeros

            Match coincidencia = Regex.Match(textoExtraido, @"\b\d{3}[- ]?\d{7}[- ]?\d{1}\b"); //Buscamos algo en el texto extraido que coincida con el patron de una cedula

            if (coincidencia.Success)
            {
                string numeroIdEncontrado = coincidencia.Value.Replace("-", "").Replace(" ", "").Trim();

                return numeroIdEncontrado == numeroIdLimpio;
            }

            return false;

        }
    }
}
