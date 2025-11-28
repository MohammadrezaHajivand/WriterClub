using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WritersClub.Domain.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public String Title { get; set; }

        public int OwnerId { get; set; }
        public User Owner { get; set; }

        public List<Post> Posts { get; set; }
    }
}


