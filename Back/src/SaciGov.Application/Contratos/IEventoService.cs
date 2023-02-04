using System.Threading.Tasks;
using SaciGov.Application.Dtos;
using SaciGov.Persistence.Models;

namespace SaciGov.Application.Contratos
{
    public interface IEventoService
    {
        Task<EventoDto> AddEventos(int userId, EventoDto model);
        Task<EventoDto> UpdateEvento(int userId, int eventoId, EventoDto model);
        Task<bool> DeleteEvento (int userId, int eventoId);

        Task<PageList<EventoDto>> GetAllEventosAsync(int userId, PageParams pageParams, bool includePalestrantes = false); // Trazer todos os eventos
        Task<EventoDto> GetEventoByIdAsync(int userId, int eventoId, bool includePalestrantes = false); // Get evento pois queremos que retorne apenas um
    }
}