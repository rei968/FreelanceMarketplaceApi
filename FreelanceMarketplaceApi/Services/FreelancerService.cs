using AutoMapper;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Models;
using FreelanceMarketplaceApi.Repositories;

namespace FreelanceMarketplaceApi.Services;

public class FreelancerService : IFreelancerService
{
    private readonly IFreelancerRepository _repository;
    private readonly IMapper _mapper;

    public FreelancerService(IFreelancerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FreelancerResponseDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<FreelancerResponseDto>>(entities);
    }

    public async Task<FreelancerResponseDto> GetByIdAsync(string id)
    {
        var freelancer = await _repository.GetByIdAsync(id);
        if (freelancer == null)
            throw new NotFoundException($"Фрілансера з ID {id} не знайдено.");

        return _mapper.Map<FreelancerResponseDto>(freelancer);
    }

    public async Task<FreelancerResponseDto> CreateAsync(CreateFreelancerDto dto)
    {
        var entity = _mapper.Map<Freelancer>(dto);
        await _repository.CreateAsync(entity);
        return _mapper.Map<FreelancerResponseDto>(entity);
    }

    public async Task<FreelancerResponseDto> UpdateAsync(string id, UpdateFreelancerDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Фрілансера з ID {id} не знайдено.");

        _mapper.Map(dto, existing);
        existing.Id = id;
        await _repository.UpdateAsync(id, existing);
        return _mapper.Map<FreelancerResponseDto>(existing);
    }

    public async Task DeleteAsync(string id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"Фрілансера з ID {id} не знайдено.");

        await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<FreelancerResponseDto>> GetVerifiedAsync()
    {
        var entities = await _repository.GetVerifiedAsync();
        return _mapper.Map<IEnumerable<FreelancerResponseDto>>(entities);
    }
}
