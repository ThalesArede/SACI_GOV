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
    public class PalestrantePersist : IPalestrantesPersist
    {
        private readonly SaciGovContext _context;

        public PalestrantePersist (SaciGovContext context)
        {
            _context = context;
            /*_context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;*/    

        }

        public async Task<Palestrante[]> GetAllPalestrantesAsync(bool includeEventos = false)
        {
            IQueryable<Palestrante> query = _context.Palestrantes
                .Include(p => p.RedesSociais);

            if (includeEventos) {
                
                query = query
                    .Include(p => p.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Evento);
            }  

            query = query.AsNoTracking().OrderBy(p => p.Id);

            return await query.ToArrayAsync();
        }

        public async Task<Palestrante[]> GetAllPalestrantesByNomeAsync(string nome, bool includeEventos = false)
        {
            IQueryable<Palestrante> query = _context.Palestrantes
                .Include(p => p.RedesSociais);

            if (includeEventos) {
                
                query = query
                    .Include(p => p.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Evento);
            }  

            query = query.AsNoTracking().OrderBy(p => p.Id)
                         .Where(p => p.Nome.ToLower().Contains(nome.ToLower()));
                        // A cada Nome, procure o Nome, converta para lowercase e analise se contém o Nome
            return await query.ToArrayAsync();
        }

        public async Task<Palestrante> GetPalestranteByIdAsync(int palestranteId, bool includeEventos = false)
        {
            IQueryable<Palestrante> query = _context.Palestrantes
                .Include(p => p.RedesSociais);

            if (includeEventos) {
                
                query = query
                    .Include(p => p.PalestrantesEventos) // A cada palestranteEventos, inclua palestrante
                    .ThenInclude(pe => pe.Evento);
            }  

            query = query.AsNoTracking().OrderBy(p => p.Id)
                         .Where(p => p.Id == palestranteId);
            
            return await query.FirstOrDefaultAsync();
        }
    }
}