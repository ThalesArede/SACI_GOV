using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SaciGov.Application.Dtos
{
    public class PalestranteDto
    {   
        public int Id { get; set; } // ID de registro e autorização
        public string Nome { get; set; } // Nome completo
        public string MiniCurriculo { get; set; } // Informações do consultor
        public string ImagemURL { get; set; } // Imagem de perfil
        public string Telefone { get; set; } // Telefone para contato
        public string Email { get; set; } // E-mail de contato - acesso
        public IEnumerable<RedeSocialDto> RedesSociais { get; set; } // Redes sociais não sei se será necessário
        public IEnumerable<PalestranteDto> Palestrantes { get; set; }
    }
}