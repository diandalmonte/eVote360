using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tesseract;
using eVote360.Application.Interfaces.Infraestructure;

namespace eVote360.Infraestructure.ExternalServices
{

    public class TesseractOcrService : IOcrService
    {
        private readonly string _dataPath;

        public TesseractOcrService(string dataPath)
        {
            _dataPath = dataPath;
        }

        public async Task<string> AnalizarDocumento(Stream imageStream, string language = "spa")
        {
            return await Task.Run(() =>
            {
                using var engine = new TesseractEngine(_dataPath, language, EngineMode.Default);
                using var img = Pix.LoadFromMemory(StreamToByteArray(imageStream));
                using var page = engine.Process(img);

                return page.GetText();
            });
        }

        private byte[] StreamToByteArray(Stream input)
        {
            using MemoryStream ms = new MemoryStream();
            input.CopyTo(ms);
            return ms.ToArray();
        }
    }
}
