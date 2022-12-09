using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Persistence.Contratos
{
    public interface IPalestrantesPersist // Onde criamos todas as chamadas da persistencia
    {
        // Palestrantes
        Task<Palestrante[]> GetAllPalestrantesByNomeAsync(string Nome, bool includeEventos);
        Task<Palestrante[]> GetAllPalestrantesAsync(bool includeEventos); // Trazer todos os palestrantes
        Task<Palestrante> GetPalestranteByIdAsync(int PalestranteId, bool includeEventos); //Get palestrante pois queremos que retorne apenas um
    }
}