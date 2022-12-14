using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;
using Microsoft.EntityFrameworkCore;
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
            /*_context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;*/     
        }

        public async Task<Evento[]> GetAllEventosAsync(bool includePalestrantes = false) // = false torna o campo opicional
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
            query = query.AsNoTracking().OrderBy(e => e.Id);

            return await query.ToArrayAsync();
        }

        public async Task<Evento[]> GetAllEventosByTemaAsync(string tema, bool includePalestrantes = false)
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
                         .Where(e => e.Tema.ToLower().Contains(tema.ToLower()));
                         // A cada evento, procure o tema, converta para lowercase e analise se contém o tema
            
            return await query.ToArrayAsync();
        }

        public async Task<Evento> GetEventoByIdAsync(int eventoId, bool includePalestrantes = false)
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
                         .Where(e => e.Id == eventoId);
                         // A cada evento, procure o tema, converta para lowercase e analise se contém o tema
            
            return await query.FirstOrDefaultAsync();
        }
    }
}