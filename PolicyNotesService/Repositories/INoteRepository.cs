using PolicyNotesService.Models;

namespace PolicyNotesService.Repositories
{
    public interface INoteRepository
    {
        Task<IEnumerable<PolicyNote>> GetAllAsync();
        Task<PolicyNote?> GetByIdAsync(int id);
        Task AddAsync(PolicyNote note);
    }
}