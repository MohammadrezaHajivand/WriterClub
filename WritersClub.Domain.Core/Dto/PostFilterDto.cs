using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WritersClub.Domain.Core.Dto
{
    public class PostFilterDto
    {
        public string? CategoryTitle { get; set; }
        public string? PostTitle { get; set; }
        public int PostWriterId { get; set; }
    }
}
