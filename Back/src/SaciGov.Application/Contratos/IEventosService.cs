using System.Threading.Tasks;
using SaciGov.Application.Dtos;

namespace SaciGov.Application.Contratos
{
    public interface IEventoService
    {
        Task<EventoDto> AddEventos(EventoDto model);
        Task<EventoDto> UpdateEvento(int eventoId, EventoDto model);
        Task<bool> DeleteEvento (int eventoId);
        Task<EventoDto[]> GetAllEventosAsync(bool includePalestrantes = false); // Trazer todos os eventos
        Task<EventoDto[]> GetAllEventosByTemaAsync(string tema, bool includePalestrantes = false);
        Task<EventoDto> GetEventoByIdAsync(int eventoId, bool includePalestrantes = false); // Get evento pois queremos que retorne apenas um
    }
}