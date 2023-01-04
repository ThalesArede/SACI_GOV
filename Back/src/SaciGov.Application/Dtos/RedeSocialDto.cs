using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SaciGov.Application.Dtos
{
    public class RedeSocialDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string URL { get; set; }
        public int? EventoId { get; set; }
        public EventoDto Evento { get; set; } // Tive que declarar Evento como nulo, swagger não estava permitindo
        public int? PalestranteId { get; set; }
        public PalestranteDto Palestrante { get; set; } // Tive que declarar Palestrante como nulo, swagger não estava permitindo
    }
}