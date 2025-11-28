using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;
using WritersClub.Infrastructure.EFCore.Persistence;

namespace WritersClub.Infrastructure.EFCore.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public List<CategoryDto> GetWriterCategories(int writerId)
    {
        return context.Categories
            .Where(c => c.OwnerId == writerId) 
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Title = c.Title,
                OwnerId = c.OwnerId
            })
            .ToList();
    }
    //public List<CategoryDto> GetWriterCategories(int writerId) //inja bayad az khod table khode category estefade mikardm na table post ha taze agaram mikhastam in karo konam bayad in method ro toye post repository mineveshtm.
    //{
    //    return context.Posts
    //        .Where(p => p.WriterId == writerId)
    //        .Select(p => p.Category)
    //        .Distinct()
    //        .Select(c => new CategoryDto
    //        {
    //            Id = c.Id,
    //            Title = c.Title,
    //            OwnerId = c.OwnerId,
    //        })
    //        .ToList();
    //}
    public bool Delete(int id)
    {
        var category = context.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return false;

        context.Categories.Remove(category);
        context.SaveChanges();

        return true;
    }
    public bool Create(CategoryDto dto)
    {
        var category = new Category
        {
            Title = dto.Title,
            OwnerId = dto.OwnerId
        };

        context.Categories.Add(category);
        context.SaveChanges();

        return true;
    }


}
