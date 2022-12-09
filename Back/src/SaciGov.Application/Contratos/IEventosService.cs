using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Application.Contratos
{
    public interface IEventoService
    {
        Task<Evento> AddEventos(Evento model);
        Task<Evento> UpdateEvento(int eventoId, Evento Model);
        Task<bool> DeleteEvento (int eventoId);
        
        Task<Evento[]> GetAllEventosAsync(bool includePalestrantes = false); // Trazer todos os eventos
        Task<Evento[]> GetAllEventosByTemaAsync(string tema, bool includePalestrantes = false);
        Task<Evento> GetEventoByIdAsync(int EventoId, bool includePalestrantes = false); // Get evento pois queremos que retorne apenas um
    }
}