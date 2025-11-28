using Microsoft.EntityFrameworkCore;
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
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public List<Post> GetAllPost()
        {
            return context.Posts.Include(p => p.Writer).Include(u=>u.Category).ToList();
        }
    }
}
