using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Persistence.Contratos
{
    public interface ILotePersist // Onde criamos todas as chamadas da persistencia // Task de Lotes
    {
        Task<Lote[]> GetLotesByEventoIdAsync(int eventoId); // Trazer todos os lotes
        Task<Lote> GetLoteByIdsAsync(int eventoId, int id); // Get evento pois queremos que retorne apenas um
    }
}