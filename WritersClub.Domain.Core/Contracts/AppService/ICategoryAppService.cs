using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.AppService
{
    public interface ICategoryAppService
    {
        List<CategoryDto> GetWriterCategories(int id);
        bool Delete(int id);
        bool Create(CategoryDto dto);
    }
}
