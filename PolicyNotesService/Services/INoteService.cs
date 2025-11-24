using PolicyNotesService.Models;

namespace PolicyNotesService.Services
{
    public interface INoteService
    {
        Task<IEnumerable<PolicyNote>> GetAllNotesAsync();
        Task<PolicyNote?> GetNoteByIdAsync(int id);
        Task<PolicyNote> CreateNoteAsync(PolicyNote note);
    }
}