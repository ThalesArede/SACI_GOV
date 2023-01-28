using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Persistence.Contratos
{
    public interface IEventoPersist // Onde criamos todas as chamadas da persistencia
    {
        // Task de Eventos

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tema">Código chave da tabela tema</param>
        /// <param name="includePalestrantes">Código chave da tabela incluir palestrantes</param>
        /// <returns></returns>
        Task<Evento[]> GetAllEventosByTemaAsync(int userId, string tema, bool includePalestrantes = false);
        Task<Evento[]> GetAllEventosAsync(int userId, bool includePalestrantes = false); // Trazer todos os eventos
        Task<Evento> GetEventoByIdAsync(int userId, int eventoId, bool includePalestrantes = false); // Get evento pois queremos que retorne apenas um
    }
}