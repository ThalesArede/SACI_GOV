using System.Collections.Generic;

namespace SaciGov.Domain
{
    public class Palestrante // Consultor e usuário logando na ferramenta
    {
        public int Id { get; set; } // ID de registro e autorização
        public string Nome { get; set; } // Nome completo
        public string MiniCurriculo { get; set; } // Informações do consultor
        public string ImagemURL { get; set; } // Imagem de perfil
        public string Telefone { get; set; } // Telefone para contato
        public string Email { get; set; } // E-mail de contato - acesso
        public IEnumerable<RedeSocial> RedesSociais { get; set; } // Redes sociais não sei se será necessário
        public IEnumerable<PalestranteEvento> PalestrantesEventos { get; set; }
    }
}