using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Application.AppService;

public class CategoryAppService(ICategoryService _categoryService) : ICategoryAppService
{
    public List<CategoryDto> GetWriterCategories(int id)
    {
        var dto = _categoryService.GetWriterCategories(id);
        if (dto == null) return null;
        return dto;
    }
    public bool Delete(int id)
    {
        return _categoryService.Delete(id);
    }
    public bool Create(CategoryDto dto)
    {
        return _categoryService.Create(dto);
    }



}
