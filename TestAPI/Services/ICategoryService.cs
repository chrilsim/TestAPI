using TestAPI.Models;

namespace TestAPI.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAll();

        Task<Category?> GetById(int id);

        Task<Category> Create(Category category);

        Task<bool> Update(int id, Category category);

        Task<bool> Delete(int id);
    }
}
