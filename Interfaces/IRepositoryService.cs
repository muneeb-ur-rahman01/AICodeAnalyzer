using AICodeAnalyzer.DTOs.Repository;

namespace AICodeAnalyzer.Interfaces
{
    public interface IRepositoryService
    {
        Task<int> AddRepositoryAsync(CreateRepositoryDto dto);

        //Task<List<RepositoryDto>> GetAllAsync();

        Task DeleteAsync(int id);
        Task<List<RepositoryDto>> GetAllRepositoriesAsync();


    }
}