using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Entities;
using WritersClub.Infrastructure.EFCore.Persistence;

namespace WritersClub.Infrastructure.EFCore.Repositories
{
    public class AuthRepository(AppDbContext contex) : IAuthRepository
    {
        public void CreateUser(User newuser)
        {
            contex.Users.Add(newuser);
            contex.SaveChanges();
        }

        public User GetByUsername(string username)
        {
            return contex.Users.FirstOrDefault(u=>u.Username == username)!;
        }
    }
}
