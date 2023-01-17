using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SaciGov.Domain;
using SaciGov.Persistence.Contextos;
using SaciGov.Persistence.Contratos;

namespace SaciGov.Persistence
{
    public class LotePersist : ILotePersist
    {
        private readonly SaciGovContext _context;

        public LotePersist(SaciGovContext context)
        {
            _context = context;

        }

        public async Task<Lote> GetLoteByIdsAsync(int eventoId, int id)
        {
            IQueryable<Lote> query = _context.Lotes;

            query = query.AsNoTracking()
                         .Where(lote => lote.EventoId == eventoId 
                                     && lote.Id == id); // Erro na aula 158.

            return await query.FirstOrDefaultAsync();
        }

        public async Task<Lote[]> GetLotesByEventoIdAsync(int eventoId)
        {
            IQueryable<Lote> query = _context.Lotes;

            query = query.AsNoTracking()
                         .Where(lote => lote.EventoId == eventoId); // Erro na aula 158.

            return await query.ToArrayAsync();
        }
    }
}