using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using SaciGov.API.Models; // Ao contrário do curso realizado, o programa não roda sem o using SaciGov.API.Models;

namespace SaciGov.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventoController : ControllerBase // : signfica estar herdando
{
    public IEnumerable<Evento> _evento = new Evento[] { // Um Array
        new Evento() {
            EventoID = 1,
            Tema = "Angular 11 e .NET 6",
            Local = "Belo horizonte",
            Lote = "Primeiro Lote",
            QtdPessoas = 250,
            DataEvento = DateTime.Now.AddDays(2).ToString("dd/MM/yyyy"),
            ImagemURL = "foto.png"
        },
        new Evento() {
            EventoID = 2,
            Tema = "Angular e suas novidades",
            Local = "São Paulo",
            Lote = "Segundo Lote",
            QtdPessoas = 350,
            DataEvento = DateTime.Now.AddDays(3).ToString("dd/MM/yyyy"),
            ImagemURL = "foto1.png"
        }
    };

    public EventoController()
    {

    }

    [HttpGet] //Chaves de requisição para chamar no Postman

    public IEnumerable<Evento> Get()
    {
        return _evento;
    }

    [HttpGet("{id}")] //Chaves de requisição com outra rota

    public IEnumerable<Evento> GetById(int id)
    {
        return _evento.Where(evento => evento.EventoID == id); // Onde, dado um evento
    }

    [HttpPost]
    public string Post()
    {
        return "Exemplo de Post";
    }

    [HttpPut("{id}")]
    public string Put(int id)
    {
        return $"Exemplo de Put com id = {id}";
    }

    [HttpDelete("{id}")]
    public string Delete(int id)
    {
        return $"Exemplo de Delete com id = {id}";
    }
}