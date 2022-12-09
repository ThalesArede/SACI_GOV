using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using SaciGov.Domain; // Ao contrário do curso realizado, o programa não roda sem o using SaciGov.API.Models;
using SaciGov.Persistence;
using SaciGov.Persistence.Contextos;

namespace SaciGov.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventosController : ControllerBase // : signfica estar herdando
{  
    private readonly SaciGovContext _context;

    public EventosController(SaciGovContext context)
    {
            _context = context;
    }

    [HttpGet] //Chaves de requisição para chamar no Postman

    public IEnumerable<Evento> Get()
    {
        return _context.Eventos; 
    }

    [HttpGet("{id}")] //Chaves de requisição com outra rota

    public Evento GetById(int id)
    {
        return _context.Eventos.FirstOrDefault(
            evento => evento.Id == id
        );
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