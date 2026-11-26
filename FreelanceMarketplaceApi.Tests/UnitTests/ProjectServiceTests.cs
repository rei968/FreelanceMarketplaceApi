using AutoMapper;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Models;
using FreelanceMarketplaceApi.Repositories;
using FreelanceMarketplaceApi.Services;
using Moq;
using Xunit;

namespace FreelanceMarketplaceApi.Tests.UnitTests;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _mockProjectRepo;
    private readonly Mock<IFreelancerRepository> _mockFreelancerRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _mockProjectRepo = new Mock<IProjectRepository>();
        _mockFreelancerRepo = new Mock<IFreelancerRepository>();
        _mockMapper = new Mock<IMapper>();

        _service = new ProjectService(
            _mockProjectRepo.Object,
            _mockFreelancerRepo.Object,
            _mockMapper.Object);
    }

    [Fact]
    public async Task GetFreelancerEarningsSummaryAsync_ValidFreelancerWithProjects_CalculatesStatisticsCorrectly()
    {
        string freelancerId = "free-123";
        var mockFreelancer = new Freelancer
        {
            Id = freelancerId,
            Name = "Олександр Коваленко",
            IsVerified = true,
            Rating = 4.9
        };

        var mockProjects = new List<FreelanceProject>
        {
            new FreelanceProject { Id = "p1", Title = "Лендінг", Budget = 3000m, Status = ProjectStatus.Completed, FreelancerId = freelancerId },
            new FreelanceProject { Id = "p2", Title = "CRM система", Budget = 7000m, Status = ProjectStatus.Completed, FreelancerId = freelancerId },
            new FreelanceProject { Id = "p3", Title = "Мобільний додаток", Budget = 5000m, Status = ProjectStatus.Assigned, FreelancerId = freelancerId }
        };

        _mockFreelancerRepo.Setup(r => r.GetByIdAsync(freelancerId))
            .ReturnsAsync(mockFreelancer);

        _mockProjectRepo.Setup(r => r.GetByFreelancerIdAsync(freelancerId))
            .ReturnsAsync(mockProjects);

        var result = await _service.GetFreelancerEarningsSummaryAsync(freelancerId);

        Assert.NotNull(result);
        Assert.Equal(freelancerId, result.FreelancerId);
        Assert.Equal(3, result.TotalProjects);
        Assert.Equal(2, result.CompletedProjects);
        Assert.Equal(1, result.ActiveProjects);
        Assert.Equal(10000m, result.TotalEarned);
        Assert.Equal(5000m, result.AverageProjectBudget);
        Assert.Equal(3000m, result.MinBudget);
        Assert.Equal(7000m, result.MaxBudget);

        _mockFreelancerRepo.Verify(r => r.GetByIdAsync(freelancerId), Times.Once);
        _mockProjectRepo.Verify(r => r.GetByFreelancerIdAsync(freelancerId), Times.Once);
    }

    [Fact]
    public async Task GetFreelancerEarningsSummaryAsync_FreelancerWithNoProjects_ReturnsZeroStatistics()
    {
        string freelancerId = "free-new";
        var mockFreelancer = new Freelancer
        {
            Id = freelancerId,
            Name = "Новачок",
            IsVerified = true,
            Rating = 5.0
        };

        _mockFreelancerRepo.Setup(r => r.GetByIdAsync(freelancerId))
            .ReturnsAsync(mockFreelancer);

        _mockProjectRepo.Setup(r => r.GetByFreelancerIdAsync(freelancerId))
            .ReturnsAsync(new List<FreelanceProject>());

        var result = await _service.GetFreelancerEarningsSummaryAsync(freelancerId);

        Assert.NotNull(result);
        Assert.Equal(0, result.TotalProjects);
        Assert.Equal(0, result.CompletedProjects);
        Assert.Equal(0m, result.TotalEarned);
        Assert.Equal(0m, result.AverageProjectBudget);
        Assert.Equal(0m, result.MinBudget);
        Assert.Equal(0m, result.MaxBudget);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task GetFreelancerEarningsSummaryAsync_EmptyOrInvalidId_ThrowsArgumentException(string? invalidId)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetFreelancerEarningsSummaryAsync(invalidId!));

        _mockFreelancerRepo.Verify(r => r.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _mockProjectRepo.Verify(r => r.GetByFreelancerIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetFreelancerEarningsSummaryAsync_FreelancerNotFound_ThrowsNotFoundException()
    {
        string nonExistentId = "non-existent-id";
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync(nonExistentId))
            .ReturnsAsync((Freelancer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetFreelancerEarningsSummaryAsync(nonExistentId));

        _mockProjectRepo.Verify(r => r.GetByFreelancerIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AssignFreelancerAsync_ValidData_AssignsFreelancerAndSavesToRepository()
    {
        string projectId = "proj-1";
        string freelancerId = "free-1";

        var project = new FreelanceProject
        {
            Id = projectId,
            Title = "API розробка",
            Budget = 2500m,
            Status = ProjectStatus.Open
        };

        var freelancer = new Freelancer
        {
            Id = freelancerId,
            Name = "Іван Тестер",
            IsVerified = true,
            Rating = 4.5
        };

        _mockProjectRepo.Setup(r => r.GetByIdAsync(projectId)).ReturnsAsync(project);
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync(freelancerId)).ReturnsAsync(freelancer);

        _mockMapper.Setup(m => m.Map<ProjectResponseDto>(It.IsAny<FreelanceProject>()))
            .Returns((FreelanceProject p) => new ProjectResponseDto
            {
                Id = p.Id,
                Status = p.Status,
                FreelancerId = p.FreelancerId,
                Title = p.Title,
                Budget = p.Budget
            });

        var result = await _service.AssignFreelancerAsync(projectId, freelancerId);

        Assert.NotNull(result);
        Assert.Equal(ProjectStatus.Assigned, result.Status);
        Assert.Equal(freelancerId, result.FreelancerId);

        _mockProjectRepo.Verify(r => r.UpdateAsync(projectId, It.Is<FreelanceProject>(p =>
            p.Status == ProjectStatus.Assigned && p.FreelancerId == freelancerId)), Times.Once);
    }

    [Fact]
    public async Task AssignFreelancerAsync_ProjectNotFound_ThrowsNotFoundException()
    {
        _mockProjectRepo.Setup(r => r.GetByIdAsync("not-found")).ReturnsAsync((FreelanceProject?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.AssignFreelancerAsync("not-found", "free-1"));
        _mockProjectRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<FreelanceProject>()), Times.Never);
    }

    [Fact]
    public async Task AssignFreelancerAsync_FreelancerNotFound_ThrowsNotFoundException()
    {
        var project = new FreelanceProject { Id = "p-1", Status = ProjectStatus.Open, Budget = 1000m };
        _mockProjectRepo.Setup(r => r.GetByIdAsync("p-1")).ReturnsAsync(project);
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync("free-unknown")).ReturnsAsync((Freelancer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.AssignFreelancerAsync("p-1", "free-unknown"));
        _mockProjectRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<FreelanceProject>()), Times.Never);
    }

    [Fact]
    public async Task AssignFreelancerAsync_ProjectNotOpen_ThrowsBusinessRuleException()
    {
        var project = new FreelanceProject
        {
            Id = "p-1",
            Status = ProjectStatus.Assigned,
            Budget = 1000m
        };
        var freelancer = new Freelancer { Id = "f-1", IsVerified = true, Rating = 4.0 };

        _mockProjectRepo.Setup(r => r.GetByIdAsync("p-1")).ReturnsAsync(project);
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync("f-1")).ReturnsAsync(freelancer);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _service.AssignFreelancerAsync("p-1", "f-1"));
        Assert.Contains("Open", ex.Message);
        _mockProjectRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<FreelanceProject>()), Times.Never);
    }

    [Fact]
    public async Task AssignFreelancerAsync_UnverifiedFreelancer_ThrowsBusinessRuleException()
    {
        var project = new FreelanceProject { Id = "p-1", Status = ProjectStatus.Open, Budget = 1000m };
        var unverifiedFreelancer = new Freelancer { Id = "f-1", IsVerified = false, Rating = 4.8 };

        _mockProjectRepo.Setup(r => r.GetByIdAsync("p-1")).ReturnsAsync(project);
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync("f-1")).ReturnsAsync(unverifiedFreelancer);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _service.AssignFreelancerAsync("p-1", "f-1"));
        Assert.Contains("верифікований", ex.Message);
        _mockProjectRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<FreelanceProject>()), Times.Never);
    }

    [Fact]
    public async Task AssignFreelancerAsync_FreelancerRatingTooLow_ThrowsBusinessRuleException()
    {
        var project = new FreelanceProject { Id = "p-1", Status = ProjectStatus.Open, Budget = 1000m };
        var lowRatingFreelancer = new Freelancer { Id = "f-1", IsVerified = true, Rating = 3.2 };

        _mockProjectRepo.Setup(r => r.GetByIdAsync("p-1")).ReturnsAsync(project);
        _mockFreelancerRepo.Setup(r => r.GetByIdAsync("f-1")).ReturnsAsync(lowRatingFreelancer);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() => _service.AssignFreelancerAsync("p-1", "f-1"));
        Assert.Contains("нижче допустимого порогу", ex.Message);
        _mockProjectRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<FreelanceProject>()), Times.Never);
    }
}
