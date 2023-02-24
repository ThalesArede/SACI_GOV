using System;
using System.Linq;
using SaciGov.Domain;
using System.Threading.Tasks;
using System.Collections.Generic;
using SaciGov.Persistence.Models;

namespace SaciGov.Persistence.Contratos
{
    public interface IPalestrantePersist : IGeralPersist // Onde criamos todas as chamadas da persistencia
    {
        Task<PageList<Palestrante>> GetAllPalestrantesAsync(PageParams pageParams, bool includeEventos = false); // Trazer todos os palestrantes
        Task<Palestrante> GetPalestranteByUserIdAsync(int userId, bool includeEventos = false); //Get palestrante pois queremos que retorne apenas um
    }
}