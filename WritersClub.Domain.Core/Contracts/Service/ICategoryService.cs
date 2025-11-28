
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.Service
{
    public interface ICategoryService
    {
        List<CategoryDto> GetWriterCategories(int id);
        bool Delete(int id);
        bool Create(CategoryDto dto);
    }
}
