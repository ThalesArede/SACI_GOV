using System.Collections.Generic;

namespace SaciGov.Application.Dtos
{
    public class PalestranteDto
    {   
        public int Id { get; set; } // ID de registro e autorização
        public string MiniCurriculo { get; set; } // Informações do consultor
        public int UserId { get; set; }
        public UserUpdateDto User { get; set; }
        public IEnumerable<RedeSocialDto> RedesSociais { get; set; }
        public IEnumerable<EventoDto> Eventos { get; set; }
    }
}