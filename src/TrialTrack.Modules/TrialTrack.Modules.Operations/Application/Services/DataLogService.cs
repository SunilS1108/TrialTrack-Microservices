using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Application.Validators;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Operations.Application.Services
{
    public class DataLogService : IDataLogService
    {
        private readonly IDataLogRepository _repository;
        private readonly IMapper _mapper;
        private readonly IdentityHttpClient _identityClient;
        private readonly StudySetupHttpClient _studySetupClient;

        public DataLogService(
            IDataLogRepository repository,
            IMapper mapper,
            IdentityHttpClient identityClient,
            StudySetupHttpClient studySetupClient)
        {
            _repository = repository;
            _mapper = mapper;
            _identityClient = identityClient;
            _studySetupClient = studySetupClient;
        }

        public async Task<IEnumerable<DataLogDto>> GetAllAsync()
            => _mapper.Map<IEnumerable<DataLogDto>>(await _repository.GetAllAsync());

        public async Task<IEnumerable<DataLogDto>> GetAllScopedAsync(
            List<int>? scopedStudyIds, List<int>? scopedSiteIds)
        {
            if (scopedStudyIds == null)
                return _mapper.Map<IEnumerable<DataLogDto>>(await _repository.GetAllAsync());

            var subjectIds = await _studySetupClient
                .GetAccessibleSubjectIdsAsync(scopedStudyIds, scopedSiteIds);

            if (subjectIds == null || subjectIds.Count == 0)
                return Enumerable.Empty<DataLogDto>();

            return _mapper.Map<IEnumerable<DataLogDto>>(
                await _repository.GetByScopedSubjectIdsAsync(subjectIds));
        }

        public async Task<IEnumerable<DataLogDto>> GetByVisitIDAsync(int visitId)
            => _mapper.Map<IEnumerable<DataLogDto>>(await _repository.GetByVisitIDAsync(visitId));

        public async Task<IEnumerable<DataLogDto>> GetFilteredAsync(DataLogFilterDto filter) // US13
            => _mapper.Map<IEnumerable<DataLogDto>>(await _repository.GetFilteredAsync(filter));

        public async Task<DataLogDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<DataLogDto>(item);
        }

        // US8 + US12 — create with user lookup
        public async Task<DataLogDto> CreateAsync(CreateDataLogDto dto)
        {
            var enteredBy = await ResolveEnteredByAsync(dto.EnteredBy);

            var log = _mapper.Map<DataLog>(dto);
            log.EnteredBy = enteredBy;
            log.CreatedAt = DateTime.UtcNow; // US15
            return _mapper.Map<DataLogDto>(await _repository.CreateAsync(log));
        }

        // US10 — DataLog status workflow
        public async Task<DataLogDto?> UpdateStatusAsync(int id, DataLogStatusTransitionDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            var validation = DataLogValidator.ValidateStatusTransition(existing.Status, dto);
            if (!validation.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", validation.Errors.Select(e => e.Message)));

            existing.Status = dto.NewStatus;
            existing.UpdatedAt = DateTime.UtcNow; // US15
            return _mapper.Map<DataLogDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<DataLogDto?> UpdateAsync(int id, UpdateDataLogDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            // US10 — prevent edit after lock
            var editable = DataLogValidator.ValidateEditable(existing.Status);
            if (!editable.IsValid)
                throw new InvalidOperationException(
                    string.Join("; ", editable.Errors.Select(e => e.Message)));

            var enteredBy = await ResolveEnteredByAsync(dto.EnteredBy);

            _mapper.Map(dto, existing);
            existing.EnteredBy = enteredBy;
            existing.UpdatedAt = DateTime.UtcNow; // US15
            return _mapper.Map<DataLogDto>(await _repository.UpdateAsync(existing));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);

        /// <summary>
        /// If EnteredBy is numeric (user ID), resolve to user name via Identity.
        /// Otherwise return as-is. Returns empty string if null/whitespace.
        /// </summary>
        private async Task<string> ResolveEnteredByAsync(string enteredBy)
        {
            if (string.IsNullOrWhiteSpace(enteredBy)) return string.Empty;

            if (int.TryParse(enteredBy, out var userId))
            {
                var name = await _identityClient.GetUserNameAsync(userId);
                if (!string.IsNullOrEmpty(name)) return name;
            }

            return enteredBy;
        }
    }
}