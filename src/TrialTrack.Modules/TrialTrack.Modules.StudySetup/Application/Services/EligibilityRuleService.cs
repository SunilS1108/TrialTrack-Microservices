using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
    public class EligibilityRuleService : IEligibilityRuleService
    {
        private readonly IEligibilityRuleRepository _repository;
        private readonly IMapper _mapper;

        public EligibilityRuleService(IEligibilityRuleRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EligibilityRuleDto>> GetAllAsync()
            => _mapper.Map<IEnumerable<EligibilityRuleDto>>(await _repository.GetAllAsync());

        public async Task<IEnumerable<EligibilityRuleDto>> GetAllScopedAsync(List<int>? scopedStudyIds)
            => _mapper.Map<IEnumerable<EligibilityRuleDto>>(await _repository.GetAllScopedAsync(scopedStudyIds));

        public async Task<IEnumerable<EligibilityRuleDto>> GetByStudyIDAsync(int studyId)
            => _mapper.Map<IEnumerable<EligibilityRuleDto>>(await _repository.GetByStudyIDAsync(studyId));

        public async Task<EligibilityRuleDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<EligibilityRuleDto>(item);
        }

        public async Task<EligibilityRuleDto> CreateAsync(CreateEligibilityRuleDto dto)
        {
            var rule = _mapper.Map<EligibilityRule>(dto);
            rule.CreatedAt = DateTime.UtcNow;
            return _mapper.Map<EligibilityRuleDto>(await _repository.CreateAsync(rule));
        }

        public async Task<EligibilityRuleDto?> UpdateAsync(int id, UpdateEligibilityRuleDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;
            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            return _mapper.Map<EligibilityRuleDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}