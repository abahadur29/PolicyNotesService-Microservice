using Moq;
using PolicyNotesService.Models;
using PolicyNotesService.Repositories;
using PolicyNotesService.Services;
using Xunit;

namespace PolicyNotesService.Tests.UnitTests
{
    public class NoteServiceTests
    {
        private readonly Mock<INoteRepository> _mockRepo;
        private readonly NoteService _service;

        public NoteServiceTests()
        {
            _mockRepo = new Mock<INoteRepository>();
            _service = new NoteService(_mockRepo.Object);
        }

        [Fact]
        public async Task CreateNote_ValidNote_CallsRepositoryAdd()
        {           
            var note = new PolicyNote { Id = 1, PolicyNumber = "POL-100", Note = "Unit Test Note" };
          
            var result = await _service.CreateNoteAsync(note);

            _mockRepo.Verify(r => r.AddAsync(note), Times.Once);
            Assert.Equal("POL-100", result.PolicyNumber);
        }

        [Fact]
        public async Task GetAllNotes_ReturnsListOfNotes()
        {
            var notes = new List<PolicyNote>
            {
                new PolicyNote { Id = 1, PolicyNumber = "A", Note = "A" },
                new PolicyNote { Id = 2, PolicyNumber = "B", Note = "B" }
            };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(notes);

            var result = await _service.GetAllNotesAsync();

            Assert.Equal(2, result.Count());
        }
    }
}