using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WritersClub.Domain.Core.Dto
{
    public class CreateUserDto
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

    }
}
