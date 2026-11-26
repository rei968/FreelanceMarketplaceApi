using AutoMapper;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Models;
using FreelanceMarketplaceApi.Repositories;

namespace FreelanceMarketplaceApi.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;
    private readonly IFreelancerRepository _freelancerRepo;
    private readonly IMapper _mapper;

    public ProjectService(
        IProjectRepository projectRepo,
        IFreelancerRepository freelancerRepo,
        IMapper mapper)
    {
        _projectRepo = projectRepo;
        _freelancerRepo = freelancerRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
    {
        var entities = await _projectRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<ProjectResponseDto>>(entities);
    }

    public async Task<ProjectResponseDto> GetByIdAsync(string id)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException($"Проєкт із ID {id} не знайдено.");

        return _mapper.Map<ProjectResponseDto>(project);
    }

    public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto)
    {
        if (dto.Budget < 500)
            throw new BusinessRuleException("Бюджет проєкту має бути не менше 500 грн.");

        var entity = _mapper.Map<FreelanceProject>(dto);
        entity.Status = ProjectStatus.Open;
        await _projectRepo.CreateAsync(entity);
        return _mapper.Map<ProjectResponseDto>(entity);
    }

    public async Task<ProjectResponseDto> UpdateAsync(string id, UpdateProjectDto dto)
    {
        var existing = await _projectRepo.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Проєкт із ID {id} не знайдено.");

        _mapper.Map(dto, existing);
        existing.Id = id;
        await _projectRepo.UpdateAsync(id, existing);
        return _mapper.Map<ProjectResponseDto>(existing);
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await _projectRepo.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Проєкт із ID {id} не знайдено.");

        await _projectRepo.DeleteAsync(id);
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetByFreelancerIdAsync(string freelancerId)
    {
        var entities = await _projectRepo.GetByFreelancerIdAsync(freelancerId);
        return _mapper.Map<IEnumerable<ProjectResponseDto>>(entities);
    }

    // =========================================================================
    // БІЗНЕС-ЗАДАЧА 1: Публікація проєкту та вибір виконавця (Варіант 26)
    // =========================================================================
    public async Task<ProjectResponseDto> AssignFreelancerAsync(string projectId, string freelancerId)
    {
        var project = await _projectRepo.GetByIdAsync(projectId);
        if (project == null)
            throw new NotFoundException($"Проєкт із ID {projectId} не знайдено.");

        var freelancer = await _freelancerRepo.GetByIdAsync(freelancerId);
        if (freelancer == null)
            throw new NotFoundException($"Фрілансера із ID {freelancerId} не знайдено.");

        if (project.Status != ProjectStatus.Open)
            throw new BusinessRuleException("Призначити виконавця можна лише на проєкт у статусі Open.");

        if (project.Budget < 500)
            throw new BusinessRuleException("Бюджет проєкту не відповідає мінімальному порогу платформи (не менше 500 грн).");

        if (!freelancer.IsVerified)
            throw new BusinessRuleException("Профіль обраного фрілансера має бути верифікований платформою.");

        if (freelancer.Rating < 3.5)
            throw new BusinessRuleException($"Рейтинг фрілансера ({freelancer.Rating:F1}) нижче допустимого порогу (не нижче 3.5).");

        project.FreelancerId = freelancerId;
        project.Status = ProjectStatus.Assigned;

        await _projectRepo.UpdateAsync(projectId, project);
        return _mapper.Map<ProjectResponseDto>(project);
    }

    // =========================================================================
    // БІЗНЕС-ЗАДАЧА 2 (ЛР5): LINQ-агрегація та аналітика доходів фрілансера
    // =========================================================================
    public async Task<FreelancerEarningsSummaryDto> GetFreelancerEarningsSummaryAsync(string freelancerId)
    {
        if (string.IsNullOrWhiteSpace(freelancerId))
            throw new ArgumentException("ID фрілансера не може бути порожнім.", nameof(freelancerId));

        var freelancer = await _freelancerRepo.GetByIdAsync(freelancerId);
        if (freelancer == null)
            throw new NotFoundException($"Фрілансера із ID {freelancerId} не знайдено.");

        var projects = (await _projectRepo.GetByFreelancerIdAsync(freelancerId)).ToList();

        if (projects.Count == 0)
        {
            return new FreelancerEarningsSummaryDto
            {
                FreelancerId = freelancerId,
                TotalProjects = 0,
                CompletedProjects = 0,
                ActiveProjects = 0,
                TotalEarned = 0m,
                AverageProjectBudget = 0m,
                MinBudget = 0m,
                MaxBudget = 0m
            };
        }

        var completedProjects = projects.Where(p => p.Status == ProjectStatus.Completed).ToList();

        return new FreelancerEarningsSummaryDto
        {
            FreelancerId = freelancerId,
            TotalProjects = projects.Count,
            CompletedProjects = completedProjects.Count,
            ActiveProjects = projects.Count(p => p.Status == ProjectStatus.Assigned),
            TotalEarned = completedProjects.Sum(p => p.Budget),
            AverageProjectBudget = Math.Round(projects.Average(p => p.Budget), 2),
            MinBudget = projects.Min(p => p.Budget),
            MaxBudget = projects.Max(p => p.Budget)
        };
    }
}
