using System;
namespace SaciGov.Domain
{
    public class RedeSocial // Não precisam estar no plural pois uma Rede pertence à apenas um palestrante
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string URL { get; set; }
        public int? EventoId { get; set; }
        public Evento? Evento { get; set; } // Tive que declarar Evento como nulo, swagger não estava permitindo
        public int? PalestranteId { get; set; }
        public Palestrante? Palestrante { get; set; } // Tive que declarar Palestrante como nulo, swagger não estava permitindo
    }
}