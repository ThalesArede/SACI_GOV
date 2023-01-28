// Dentro do Domain encontramos os nomes de definição para as tabelas no Banco de Dados
using System;
using System.Collections.Generic;
using SaciGov.Domain;
using SaciGov.Domain.Identity;

namespace SaciGov.Domain


{
    public class Evento
    {
        public int Id { get; set; } // Busca de laudos por ID (protocolo gerado)
        public string Local { get; set; } //Estado (UF); Municipio; Logradouro (Rua); Número; CEP
        public DateTime? DataEvento {get; set; } // Numero de matricula imobiliária e Registro de cartório
        public string Tema { get; set; } // Área do terreno; De construção; Real privativa; Uso comum; Real total; Fração ideal; Dimensões do imóvel
        public int QtdPessoas { get; set; } // Características; infraestrutura disponíveis no logradouro e na região onde se encontra o imóve
        public string ImagemURL {get; set; } // Relatório fotográfico da data da vistoria realizada no imóvel
        public string Telefone { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public IEnumerable<Lote> Lotes { get; set; } // Construções; Benfeitorias; Instalações
        public IEnumerable<RedeSocial> RedesSociais { get; set; } // Retorna uma lista de redes sociais
        public IEnumerable<PalestranteEvento> PalestrantesEventos { get; set; } // Retorna uma lista de palestrantes
    }
}