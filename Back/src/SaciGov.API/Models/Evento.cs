namespace SaciGov.API.Models
{
    public class Evento
    {
        public int EventoID {get; set; } // Busca de laudos por ID (protocolo gerado)

        public string Local {get; set; } //Estado (UF); Municipio; Logradouro (Rua); Número; CEP

        public string DataEvento {get; set; } // Numero de matricula imobiliária e Registro de cartório

        public string Tema {get; set; } // Área do terreno; De construção; Real privativa; Uso comum; Real total; Fração ideal; Dimensões do imóvel

        public int QtdPessoas {get; set; } // Características; infraestrutura disponíveis no logradouro e na região onde se encontra o imóve

        public string Lote {get; set; } // Construções; Benfeitorias; Instalações

        public string ImagemURL {get; set; } // Relatório fotográfico da data da vistoria realizada no imóvel

    }
}