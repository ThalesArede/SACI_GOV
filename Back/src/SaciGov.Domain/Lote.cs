using System;

namespace SaciGov.Domain
{
    public class Lote // Construções; Benfeitorias; Instalações
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public int Quantidade { get; set; }
        public int EventoId { get; set; }
        public Evento? Evento { get; set; }

        /* Tive que declarar evento 
        como possivelmente nulo (?) pois o Swagger estava exigindo que 
        preenchessemos eventos para dar um Update*/ 
    }
}