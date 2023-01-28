using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SaciGov.Domain.Identity
{
    public class Role : IdentityRole<int> // Responsável pelo Admin
    {
        public List<UserRole> UserRoles { get; set; }
    }
}