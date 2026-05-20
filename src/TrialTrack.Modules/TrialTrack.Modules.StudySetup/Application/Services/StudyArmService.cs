using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Application.Validators;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
    public class StudyArmService : IStudyArmService
    {
        private readonly IStudyArmRepository _repository;
        private readonly IMapper _mapper;

        public StudyArmService(IStudyArmRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudyArmDto>> GetAllAsync()
            => _mapper.Map<IEnumerable<StudyArmDto>>(await _repository.GetAllAsync());

        public async Task<IEnumerable<StudyArmDto>> GetAllScopedAsync(List<int>? scopedStudyIds)
            => _mapper.Map<IEnumerable<StudyArmDto>>(await _repository.GetAllScopedAsync(scopedStudyIds));

        public async Task<IEnumerable<StudyArmDto>> GetByStudyIDAsync(int studyId)
            => _mapper.Map<IEnumerable<StudyArmDto>>(await _repository.GetByStudyIDAsync(studyId));

        public async Task<StudyArmDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<StudyArmDto>(item);
        }

        public async Task<StudyArmDto> CreateAsync(CreateStudyArmDto dto)
        {
            var existing = await _repository.GetByStudyIDAsync(dto.StudyID);
            var validation = StudyValidator.ValidateAllocationRatios(existing, dto.AllocationRatio);
            if (!validation.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", validation.Errors.Select(e => e.Message)));

            var arm = _mapper.Map<StudyArm>(dto);
            arm.CreatedAt = DateTime.UtcNow;
            return _mapper.Map<StudyArmDto>(await _repository.CreateAsync(arm));
        }

        public async Task<StudyArmDto?> UpdateAsync(int id, UpdateStudyArmDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            var allArms = await _repository.GetByStudyIDAsync(existing.StudyID);
            var validation = StudyValidator.ValidateAllocationRatios(allArms, dto.AllocationRatio, id);
            if (!validation.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", validation.Errors.Select(e => e.Message)));

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            return _mapper.Map<StudyArmDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}
