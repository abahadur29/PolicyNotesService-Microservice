using PolicyNotesService.Repositories;
using PolicyNotesService.Models;

namespace PolicyNotesService.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repository;

        public NoteService(INoteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PolicyNote>> GetAllNotesAsync() =>
            await _repository.GetAllAsync();

        public async Task<PolicyNote?> GetNoteByIdAsync(int id) =>
            await _repository.GetByIdAsync(id);

        public async Task<PolicyNote> CreateNoteAsync(PolicyNote note)
        {
            if (string.IsNullOrWhiteSpace(note.PolicyNumber))
                throw new ArgumentException("Policy Number is required.");

            await _repository.AddAsync(note);
            return note;
        }
    }
}