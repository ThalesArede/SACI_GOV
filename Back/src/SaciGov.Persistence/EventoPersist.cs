using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SaciGov.Domain;
using SaciGov.Persistence.Contratos;
using SaciGov.Persistence.Contextos;

namespace SaciGov.Persistence
{
    public class EventoPersist : IEventoPersist
    {
        private readonly SaciGovContext _context;

        public EventoPersist (SaciGovContext context)
        {
            _context = context;
            // _context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;  
        }

        public async Task<Evento[]> GetAllEventosAsync(int userId, bool includePalestrantes = false) // = false torna o campo opicional
        {
            IQueryable<Evento> query = _context.Eventos
                .Include(e => e.Lotes)
                .Include(e => e.RedesSociais);

            if (includePalestrantes) 
            {       
                query = query
                    .Include(e => e.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Palestrante);
            }  
            query = query.AsNoTracking()
                         .Where(e => e.UserId == userId)
                         .OrderBy(e => e.Id);

            return await query.ToArrayAsync();
        }

        public async Task<Evento[]> GetAllEventosByTemaAsync(int userId, string tema, bool includePalestrantes = false)
        {
            IQueryable<Evento> query = _context.Eventos
                .Include(e => e.Lotes)
                .Include(e => e.RedesSociais);

            if (includePalestrantes) {
                
                query = query
                    .Include(e => e.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Palestrante);
            }  
            // A cada evento, procure o tema, converta para lowercase e analise se contém o tema                       
            query = query.AsNoTracking().OrderBy(e => e.Id)
                         .Where(e => e.Tema.ToLower().Contains(tema.ToLower()) && 
                                     e.UserId == userId);
                         
            return await query.ToArrayAsync();
        }

        public async Task<Evento> GetEventoByIdAsync(int userId, int eventoId, bool includePalestrantes = false)
        {
            IQueryable<Evento> query = _context.Eventos
                .Include(e => e.Lotes)
                .Include(e => e.RedesSociais);

            if (includePalestrantes) {
                
                query = query
                    .Include(e => e.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Palestrante);
            }  
                                    
            query = query.AsNoTracking().OrderBy(e => e.Id)
                         .Where(e => e.Id == eventoId && e.UserId == userId);
                         // A cada evento, procure o tema, converta para lowercase e analise se contém o tema
            
            return await query.FirstOrDefaultAsync();
        }
    }
}