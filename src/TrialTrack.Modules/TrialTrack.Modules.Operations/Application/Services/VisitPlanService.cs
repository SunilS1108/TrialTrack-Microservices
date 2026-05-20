using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Operations.Application.Services
{
    public class VisitPlanService : IVisitPlanService
    {
        private readonly IVisitPlanRepository _repository;
        private readonly IMapper _mapper;
        private readonly StudySetupHttpClient _studySetupClient;

        public VisitPlanService(
            IVisitPlanRepository repository,
            IMapper mapper,
            StudySetupHttpClient studySetupClient)
        {
            _repository = repository;
            _mapper = mapper;
            _studySetupClient = studySetupClient;
        }

        public async Task<IEnumerable<VisitPlanDto>> GetAllAsync()
            => _mapper.Map<IEnumerable<VisitPlanDto>>(await _repository.GetAllAsync());

        public async Task<IEnumerable<VisitPlanDto>> GetAllScopedAsync(List<int>? scopedStudyIds)
            => _mapper.Map<IEnumerable<VisitPlanDto>>(await _repository.GetAllScopedAsync(scopedStudyIds));

        public async Task<IEnumerable<VisitPlanDto>> GetByStudyIDAsync(int studyId)
            => _mapper.Map<IEnumerable<VisitPlanDto>>(await _repository.GetByStudyIDAsync(studyId));

        public async Task<VisitPlanDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<VisitPlanDto>(item);
        }

        public async Task<VisitPlanDto> CreateAsync(CreateVisitPlanDto dto)
        {
            // Validate Study exists in StudySetup before creating a plan for it
            var studyExists = await _studySetupClient.StudyExistsAsync(dto.StudyID);
            if (!studyExists)
                throw new InvalidOperationException(
                    $"Study {dto.StudyID} not found in StudySetup (service unreachable or study does not exist).");

            var plan = _mapper.Map<VisitPlan>(dto);
            plan.CreatedAt = DateTime.UtcNow;
            return _mapper.Map<VisitPlanDto>(await _repository.CreateAsync(plan));
        }

        public async Task<VisitPlanDto?> UpdateAsync(int id, UpdateVisitPlanDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;
            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            return _mapper.Map<VisitPlanDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}