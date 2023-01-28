using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SaciGov.Application.Dtos
{
    public class EventoDto
    {
        public int Id { get; set; }
        public string Local { get; set; }
        public string DataEvento {get; set; }
        
        
        [Required (ErrorMessage = "O campo {0} é obrigatório."), // - Exibe a mensagem que o campo TEMA é obrigatório para darmos um PUT no Swagger -
         StringLength(60, MinimumLength = 3, 
                          ErrorMessage = "Intervalo permitido de 3 a 60 caracteres.")]
        public string Tema { get; set; }


        [Display(Name = "Quantidade de pessoas")]
        [Range(1, 12000, ErrorMessage = "{0} não pode ser menor que 1 e maior que 120.000")]
        public int QtdPessoas { get; set; }


        [RegularExpression(@".*\.(gif|jpe?g|bmp|png)$",
            ErrorMessage = "Não é um formato de imagem válido. (gif, jpeg, jpg, bmp e png)")]
        public string ImagemURL {get; set; }


        [Required(ErrorMessage = "O campo {0} é orbigatório.")]
        [Phone(ErrorMessage = "O campo {0} possui número inválido")]
        public string Telefone { get; set; }
        

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [Display(Name = "e-mail")]
        [EmailAddress(ErrorMessage = "O {0} não é válido.")] // -- Exibe a mensagem que o campo EMAIL é obrigatório ser válido para darmos um PUT no Swagger --
        public string Email { get; set; }
        
        
        public int UserId { get; set; }
        public UserDto UserDto { get; set; }
        public IEnumerable<LoteDto> Lotes { get; set; }
        public IEnumerable<RedeSocialDto> RedesSociais { get; set; }
        public IEnumerable<PalestranteDto> Palestrantes { get; set; }
    }
}