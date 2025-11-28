using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Service.Service
{
    public class CategoryService(ICategoryRepository _categoryRepo) : ICategoryService
    {
        public List<CategoryDto> GetWriterCategories(int id)
        {
            return _categoryRepo.GetWriterCategories(id);
        }
        public bool Delete(int id)
        {
            return _categoryRepo.Delete(id);
        }
        public bool Create(CategoryDto dto)
        {
            return _categoryRepo.Create(dto);
        }
    }
}
