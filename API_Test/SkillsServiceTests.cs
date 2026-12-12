using API.Dtos;
using API.Entities;
using API.Infrastructure.Repositories.Interfaces;
using API.Services;
using API.Services.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace API_Tests;

public class SkillsServiceTests
{
    private readonly ISkillsRepository _repo = Substitute.For<ISkillsRepository>();
    private readonly ISkillsService _sut;

    public SkillsServiceTests()
    {
        _sut = new SkillsService(_repo, NullLogger<SkillsService>.Instance);
    }

    [Fact]
    public async Task AddSkillAsync_ReturnsSuccess_WhenSaveWorks()
    {
        var dto = new SkillDto("Backend", "C#");

        var result = await _sut.AddSkillAsync(dto, CancellationToken.None);

        Assert.True(result.IsSuccess);
        await _repo.Received(1).AddAsync(Arg.Any<Skill>(), Arg.Any<CancellationToken>());
        await _repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddSkillAsync_ReturnsFailure_WhenDatabaseThrows()
    {
        _repo.SaveChangesAsync(Arg.Any<CancellationToken>())
             .ThrowsAsync(new InvalidOperationException("db down"));

        var result = await _sut.AddSkillAsync(new SkillDto("Backend", "C#"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.DoesNotContain("db down", result.Error);
    }

    [Fact]
    public async Task DeleteSkillAsync_ReturnsFailure_WhenSkillNotFound()
    {
        _repo.GetSkillByNameAndCategoryAsync("C#", "Backend", Arg.Any<CancellationToken>())
             .Returns((Skill?)null);

        var result = await _sut.DeleteSkillAsync(new SkillDto("Backend", "C#"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("Skill not found.", result.Error);
    }

    [Fact]
    public async Task GetAllSkillsAsync_ReturnsSkillsSortedByCategoryThenName()
    {
        _repo.GetAllSkillsAsync(Arg.Any<CancellationToken>()).Returns(new List<Skill>
        {
            new() { Category = "Frontend", Name = "React" },
            new() { Category = "Backend", Name = "SQL" },
            new() { Category = "Backend", Name = "C#" },
        });

        var result = await _sut.GetAllSkillsAsync(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(new[] { "C#", "SQL", "React" }, result.Value!.Select(s => s.Name));
    }
}