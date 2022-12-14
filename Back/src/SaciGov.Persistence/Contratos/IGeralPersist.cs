using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain;

namespace SaciGov.Persistence.Contratos
{
    public interface IGeralPersist // Onde criamos todas as chamadas da persistencia
    {

        //Nossos itens gerais, qualquer ADD, UPT e DEL, passará por estes itens
        void Add<T>(T entity) where T: class;
        void Update<T>(T entity) where T: class;
        void Delete<T>(T entity) where T: class;
        void DeleteRange<T>(T[] entity) where T: class; // Para deletar vários de uma vez
        Task<bool> SaveChangeAsync();
        Task<bool> SaveChangesAsync();
    }
}