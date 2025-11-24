using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PolicyNotesService.Data;
using PolicyNotesService.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PolicyNotesService.Tests.IntegrationTests
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase("ChubbTestDB");
                });
            });
        }
    }

    public class NotesIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public NotesIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostNote_Returns201Created()
        {
            var newNote = new PolicyNote { Id = 50, PolicyNumber = "INT-Future", Note = "Future Proofing Test" };

            var response = await _client.PostAsJsonAsync("/notes", newNote);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetNotes_Returns200OK()
        {
            var response = await _client.GetAsync("/notes");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetNoteById_Returns404_WhenMissing()
        {
            var response = await _client.GetAsync("/notes/9999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
        [Fact]
        public async Task GetNoteById_Returns200_WhenFound()
        {    
            var newNote = new PolicyNote { Id = 0, PolicyNumber = "FIND-ME", Note = "Find this note" };
            var postResponse = await _client.PostAsJsonAsync("/notes", newNote);

            var createdNote = await postResponse.Content.ReadFromJsonAsync<PolicyNote>();
            int idToFind = createdNote!.Id;

            var getResponse = await _client.GetAsync($"/notes/{idToFind}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }
    }
}