namespace SaciGov.Domain
{
    public class PalestranteEvento
    /* Criado para fazer a assossicação entre eventos e palestrantes pois 
    um mesmo evento pode ter vários palestrantes e vários palestrantes po-
    dem ir aos vários eventos */

    {  
        public int PalestranteId { get; set; }
        public Palestrante Palestrante { get; set; }
        public int EventoId { get; set; }
        public Evento? Evento { get; set; } // Talvez troque my por Eventos
    }
}