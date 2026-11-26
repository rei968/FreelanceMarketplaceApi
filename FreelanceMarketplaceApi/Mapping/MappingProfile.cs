using AutoMapper;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // 1. Мапінг для Freelancer
        CreateMap<Freelancer, FreelancerResponseDto>();
        CreateMap<CreateFreelancerDto, Freelancer>();
        CreateMap<UpdateFreelancerDto, Freelancer>();

        // 2. Мапінг для FreelanceProject
        CreateMap<FreelanceProject, ProjectResponseDto>();
        CreateMap<CreateProjectDto, FreelanceProject>();
        CreateMap<UpdateProjectDto, FreelanceProject>();

        // 3. Мапінг для MilestoneContract
        CreateMap<MilestoneContract, MilestoneResponseDto>();
        CreateMap<CreateMilestoneDto, MilestoneContract>();
        CreateMap<UpdateMilestoneDto, MilestoneContract>();
    }
}
