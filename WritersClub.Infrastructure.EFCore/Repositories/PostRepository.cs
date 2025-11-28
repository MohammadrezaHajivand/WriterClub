using Microsoft.EntityFrameworkCore;
using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;
using WritersClub.Infrastructure.EFCore.Persistence;

namespace WritersClub.Infrastructure.EFCore.Repositories;

public class PostRepository(AppDbContext context) : IPostRepository
{
    public ShowPostDto GetById(int id)
    {
        var dto = context.Posts
            .Where(p => p.Id == id)
            .Select(p => new ShowPostDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                ImagePath = p.ImagePath,
                CreatedAt = p.CreatedAt,
                WriterId = p.WriterId,
                Writer = p.Writer.FullName,
                Category = p.Category.Title,
                Comments = p.Comments.Select(c => new CommentDto
                {
                    Id = c.Id,
                    UserName = c.UserName,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt
                }).ToList()
            })
            .FirstOrDefault();

        return dto!;
    }



    public List<ShowPostDto> GetPostsByWriterId(int writerId)
    {
        return context.Posts
        .Where(p => p.WriterId == writerId)
        .Select(p => new ShowPostDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            ImagePath = p.ImagePath,
            Writer = p.Writer.FullName,
            Category = p.Category.Title,
            CreatedAt = p.CreatedAt,
        })
        .ToList();

    }

    public bool Update(ShowPostDto dto)
    {
        var post = context.Posts.FirstOrDefault(p => p.Id == dto.Id);
        if (post == null) return false;

        post.Title = dto.Title;
        post.Description = dto.Description;
        post.ImagePath = dto.ImagePath;
        context.SaveChanges();
        return true;
    }
    public int GetWriterIdByPostId(int postId)
    {
        return context.Posts
            .Where(p => p.Id == postId)
            .Select(p => p.WriterId)
            .FirstOrDefault();
    }
    public bool DeletePost(int postId)
    {
        var post = context.Posts.FirstOrDefault(p => p.Id == postId);
        if (post == null) return false;
        context.Posts.Remove(post);
        context.SaveChanges();
        return true;
    }

    public List<ShowPostDto> GetFilteredPosts(PostFilterDto dto)
    {
        var post = context.Posts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.PostTitle))
        {
            post = post.Where(p => p.Title.Contains(dto.PostTitle));
        }

        if (!string.IsNullOrWhiteSpace(dto.CategoryTitle))
        {
            post = post.Where(p => p.Category.Title == dto.CategoryTitle);
        }

        return post.Select(p => new ShowPostDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            ImagePath = p.ImagePath,
            Writer = p.Writer.FullName,
            Category = p.Category.Title,
            CreatedAt = p.CreatedAt,
        }).ToList();
    }
}