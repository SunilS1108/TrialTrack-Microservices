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
    public class StudyService : IStudyService
    {
        private readonly IStudyRepository _repository;
        private readonly IMapper _mapper;

        public StudyService(IStudyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudyDto>> GetAllAsync()
            => _mapper.Map<IEnumerable<StudyDto>>(await _repository.GetAllAsync());

        public async Task<IEnumerable<StudyDto>> GetAllScopedAsync(List<int>? scopedStudyIds)
            => _mapper.Map<IEnumerable<StudyDto>>(await _repository.GetAllScopedAsync(scopedStudyIds));

        public async Task<StudyDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<StudyDto>(item);
        }

        public async Task<StudyDetailDto?> GetDetailByIdAsync(int id)
        {
            var item = await _repository.GetByIdWithDetailsAsync(id);
            return item == null ? null : _mapper.Map<StudyDetailDto>(item);
        }

        public async Task<StudyDto?> GetByProtocolNoAsync(string protocolNo)
        {
            var item = await _repository.GetByProtocolNoAsync(protocolNo);
            return item == null ? null : _mapper.Map<StudyDto>(item);
        }

        public async Task<StudyDto> CreateAsync(CreateStudyDto dto)
        {
            var validation = StudyValidator.ValidateCreateStudy(dto);
            if (!validation.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", validation.Errors.Select(e => e.Message)));

            if (await _repository.ProtocolNoExistsAsync(dto.ProtocolNo))
                throw new InvalidOperationException(
                    $"ProtocolNo '{dto.ProtocolNo}' already exists.");

            var study = _mapper.Map<Study>(dto);
            study.CreatedAt = DateTime.UtcNow;
            return _mapper.Map<StudyDto>(await _repository.CreateAsync(study));
        }

        public async Task<StudyDto?> UpdateAsync(int id, UpdateStudyDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            var dateValidation = StudyValidator.ValidateDates(dto.StartDate, dto.EndDate);
            if (!dateValidation.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", dateValidation.Errors.Select(e => e.Message)));

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            return _mapper.Map<StudyDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}
