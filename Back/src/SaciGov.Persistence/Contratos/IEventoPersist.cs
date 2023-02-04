using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;
using SaciGov.Persistence.Models;

namespace SaciGov.Persistence.Contratos
{
    public interface IEventoPersist // Onde criamos todas as chamadas da persistencia
    {
        Task<PageList<Evento>> GetAllEventosAsync(int userId, PageParams pageParams, bool includePalestrantes = false); // Trazer todos os eventos
        Task<Evento> GetEventoByIdAsync(int userId, int eventoId, bool includePalestrantes = false); // Get evento pois queremos que retorne apenas um
    }
}