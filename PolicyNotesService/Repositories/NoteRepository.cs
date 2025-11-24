using Microsoft.EntityFrameworkCore;
using PolicyNotesService.Data;
using PolicyNotesService.Models;

namespace PolicyNotesService.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly AppDbContext _context;

        public NoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PolicyNote>> GetAllAsync() =>
            await _context.PolicyNotes.ToListAsync();

        public async Task<PolicyNote?> GetByIdAsync(int id) =>
            await _context.PolicyNotes.FindAsync(id);

        public async Task AddAsync(PolicyNote note)
        {
            _context.PolicyNotes.Add(note);
            await _context.SaveChangesAsync();
        }
    }
}