using AutoMapper;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Models;
using FreelanceMarketplaceApi.Repositories;

namespace FreelanceMarketplaceApi.Services;

public class MilestoneService : IMilestoneService
{
    private readonly IMilestoneRepository _milestoneRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IMapper _mapper;

    public MilestoneService(
        IMilestoneRepository milestoneRepo,
        IProjectRepository projectRepo,
        IMapper mapper)
    {
        _milestoneRepo = milestoneRepo;
        _projectRepo = projectRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MilestoneResponseDto>> GetAllAsync()
    {
        var entities = await _milestoneRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<MilestoneResponseDto>>(entities);
    }

    public async Task<MilestoneResponseDto> GetByIdAsync(string id)
    {
        var entity = await _milestoneRepo.GetByIdAsync(id);
        if (entity == null)
            throw new NotFoundException($"Етап із ID {id} не знайдено.");

        return _mapper.Map<MilestoneResponseDto>(entity);
    }

    public async Task<IEnumerable<MilestoneResponseDto>> GetByProjectIdAsync(string projectId)
    {
        var entities = await _milestoneRepo.GetByProjectIdAsync(projectId);
        return _mapper.Map<IEnumerable<MilestoneResponseDto>>(entities);
    }

    public async Task<MilestoneResponseDto> CreateAsync(CreateMilestoneDto dto)
    {
        var project = await _projectRepo.GetByIdAsync(dto.ProjectId);
        if (project == null)
            throw new NotFoundException($"Проєкт із ID {dto.ProjectId} не знайдено.");

        if (dto.Amount <= 0)
            throw new BusinessRuleException("Сума етапу має бути більшою за 0 грн.");

        var entity = _mapper.Map<MilestoneContract>(dto);
        entity.Status = MilestoneStatus.Pending;
        await _milestoneRepo.CreateAsync(entity);
        return _mapper.Map<MilestoneResponseDto>(entity);
    }

    public async Task<MilestoneResponseDto> UpdateAsync(string id, UpdateMilestoneDto dto)
    {
        var existing = await _milestoneRepo.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Етап із ID {id} не знайдено.");

        _mapper.Map(dto, existing);
        existing.Id = id;
        await _milestoneRepo.UpdateAsync(id, existing);
        return _mapper.Map<MilestoneResponseDto>(existing);
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await _milestoneRepo.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Етап із ID {id} не знайдено.");

        await _milestoneRepo.DeleteAsync(id);
    }

    // =========================================================================
    // БІЗНЕС-ЗАДАЧА 2: Фінансування етапу та резервування коштів (Escrow)
    // =========================================================================
    public async Task<MilestoneResponseDto> FundMilestoneAsync(string milestoneId)
    {
        var milestone = await _milestoneRepo.GetByIdAsync(milestoneId);
        if (milestone == null)
            throw new NotFoundException($"Етап із ID {milestoneId} не знайдено.");

        if (milestone.Status != MilestoneStatus.Pending)
            throw new BusinessRuleException($"Неможливо профінансувати етап у поточному статусі: {milestone.Status}. Очікується Pending.");

        milestone.Status = MilestoneStatus.Funded;
        milestone.FundedAt = DateTime.UtcNow;

        await _milestoneRepo.UpdateAsync(milestoneId, milestone);
        return _mapper.Map<MilestoneResponseDto>(milestone);
    }

    // =========================================================================
    // Здача роботи на перевірку замовнику
    // =========================================================================
    public async Task<MilestoneResponseDto> SubmitWorkAsync(string milestoneId, string repositoryUrl)
    {
        var milestone = await _milestoneRepo.GetByIdAsync(milestoneId);
        if (milestone == null)
            throw new NotFoundException($"Етап із ID {milestoneId} не знайдено.");

        if (milestone.Status != MilestoneStatus.Funded)
            throw new BusinessRuleException("Роботу можна здавати лише для етапу, який було профінансовано в Escrow (статус Funded).");

        milestone.RepositoryUrl = repositoryUrl;
        milestone.Status = MilestoneStatus.UnderReview;

        await _milestoneRepo.UpdateAsync(milestoneId, milestone);
        return _mapper.Map<MilestoneResponseDto>(milestone);
    }

   
    public async Task<ApproveMilestoneResultDto> ApproveAndReleaseAsync(string milestoneId)
    {
        var milestone = await _milestoneRepo.GetByIdAsync(milestoneId);
        if (milestone == null)
            throw new NotFoundException($"Етап із ID {milestoneId} не знайдено.");

        if (milestone.Status != MilestoneStatus.UnderReview)
            throw new BusinessRuleException($"Прийняти роботу можна лише зі статусу UnderReview. Поточний статус: {milestone.Status}.");

        decimal fee = Math.Round(milestone.Amount * 0.10m, 2);
        decimal payout = milestone.Amount - fee;

        milestone.Status = MilestoneStatus.Completed;
        await _milestoneRepo.UpdateAsync(milestoneId, milestone);

        return new ApproveMilestoneResultDto
        {
            MilestoneId = milestone.Id,
            TotalAmount = milestone.Amount,
            PlatformFee = fee,
            FreelancerPayout = payout,
            Status = milestone.Status,
            Message = $"Роботу успішно прийнято! Кошти виплачено фрілансеру: {payout:N2} грн (комісія платформи 10%: {fee:N2} грн)."
        };
    }
}
