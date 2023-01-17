using System.Threading.Tasks;
using SaciGov.Persistence.Contratos;
using SaciGov.Persistence.Contextos;

namespace SaciGov.Persistence
{
    public class GeralPersist : IGeralPersist
    {
        private readonly SaciGovContext _context;

        public GeralPersist (SaciGovContext context)
        {
            _context = context;
            
        }

        public void Add<T>(T entity) where T : class
        {
            _context.AddAsync(entity);
        }

           public void Update<T>(T entity) where T : class
        {
            _context.Update(entity);
        }

        public void Delete<T>(T entity) where T : class
        {
            _context.Remove(entity);
        }

        public void DeleteRange<T>(T[] entityArray) where T : class
        {
            _context.RemoveRange(entityArray);
        }

         public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}