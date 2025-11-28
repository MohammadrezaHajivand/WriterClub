

using WritersClub.Domain.Core.Dto;


namespace WritersClub.Domain.Core.Contracts.Repository
{
    public interface ICategoryRepository
    {
        List<CategoryDto> GetWriterCategories(int id);
        bool Delete(int id);
        bool Create(CategoryDto dto);
    }
}
