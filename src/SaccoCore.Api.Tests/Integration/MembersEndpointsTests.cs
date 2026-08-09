using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using SaccoCore.Application.Members.Commands.CreateMember;
using SaccoCore.Application.Members.Queries.GetMemberById;

namespace SaccoCore.Api.Tests.Integration;

// Runs against the real ASP.NET Core pipeline (DI, EF Core, FluentValidation, exception
// middleware) over the developer's local SaccoCoreDb, per appsettings.json's DefaultConnection.
// A SQL Server instance with that database (migrated via `dotnet ef database update`) must be
// reachable for these tests to pass.
public class MembersEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MembersEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"))
            .CreateClient();
    }

    [Fact]
    public async Task GetById_WithUnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/v1/members/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidCommand_PersistsAndIsRetrievable()
    {
        // A unique NationalId/phone per run avoids colliding with rows left by earlier test runs,
        // since NationalId has a unique index in the database.
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..10];
        var command = new CreateMemberCommand(
            FirstName: "Test",
            LastName: "Member",
            NationalId: $"T{uniqueSuffix}",
            PhoneNumber: $"+2547{uniqueSuffix[..8]}",
            Email: $"{uniqueSuffix}@example.com",
            DateOfBirth: new DateOnly(1995, 1, 1));

        var createResponse = await _client.PostAsJsonAsync("/api/v1/members", command);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);

        var createdId = await createResponse.Content.ReadFromJsonAsync<Guid>();
        Assert.NotEqual(Guid.Empty, createdId);

        var getResponse = await _client.GetAsync(createResponse.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var member = await getResponse.Content.ReadFromJsonAsync<MemberDto>();
        Assert.NotNull(member);
        Assert.Equal(createdId, member!.Id);
        Assert.Equal(command.FirstName, member.FirstName);
        Assert.Equal(command.LastName, member.LastName);
        Assert.Equal("PendingKyc", member.Status);
    }

    [Fact]
    public async Task Create_WithMissingFirstName_ReturnsBadRequest()
    {
        var command = new CreateMemberCommand(
            FirstName: "",
            LastName: "Member",
            NationalId: Guid.NewGuid().ToString("N")[..10],
            PhoneNumber: "+254700000000",
            Email: null,
            DateOfBirth: new DateOnly(1995, 1, 1));

        var response = await _client.PostAsJsonAsync("/api/v1/members", command);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
