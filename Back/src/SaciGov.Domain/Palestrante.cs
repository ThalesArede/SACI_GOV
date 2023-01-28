using System.Collections.Generic;
using SaciGov.Domain.Identity;

namespace SaciGov.Domain
{
    public class Palestrante // Consultor e usuário logando na ferramenta
    {
        public int Id { get; set; } // ID de registro e autorização
        public string MiniCurriculo { get; set; } // Informações do consultor
        public int UserId { get; set; }
        public User User { get; set; }
        public IEnumerable<RedeSocial> RedesSociais { get; set; } // Redes sociais não sei será necessário
        public IEnumerable<PalestranteEvento> PalestrantesEventos { get; set; }
    }
}