using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Persistence.Contratos
{
    public interface ILotePersist // Onde criamos todas as chamadas da persistencia // Task de Lotes

    {
        /// <summary>
        /// Método Get que retornará uma lista de lotes por eventoId.
        /// </summary>
        /// <param name="eventoId">Código chave da tabela Eventos</param>
        /// <returns>Array de lotes</returns>
        Task<Lote[]> GetLotesByEventoIdAsync(int eventoId); // Trazer todos os lotes

        /// <summary>
        /// Método Get que retornará apenas 1 lote
        /// </summary>
        /// <param name="eventoId">Código chave da tabela Eventos</param>
        /// <param name="id">Código chave do lote</param>
        /// <returns>Apenas 1 lote</returns>
        Task<Lote> GetLoteByIdsAsync(int eventoId, int id); // Get evento pois queremos que retorne apenas um
    }
}