using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SaciGov.Domain.Identity;
using SaciGov.Persistence.Contextos;
using SaciGov.Persistence.Contratos;
using Microsoft.EntityFrameworkCore;

namespace SaciGov.Persistence
{
    public class UserPersist : GeralPersist, IUserPersist
    {
        private readonly SaciGovContext _context;

        public UserPersist(SaciGovContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetUserByUserNameAsync(string userName)
        {
            return await _context.Users.SingleOrDefaultAsync(user => user
                                 .UserName == userName.ToLower());
        }
    }
}