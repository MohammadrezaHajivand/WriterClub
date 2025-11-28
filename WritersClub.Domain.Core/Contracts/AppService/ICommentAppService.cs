using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.AppService;

public interface ICommentAppService
{
    void AddComment(int postId, CommentDto dto);
    List<CommentDto> ShowCommentsByPostId(int postId);
}


