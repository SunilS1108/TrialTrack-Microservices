using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
    public class SiteService : ISiteService
    {
        private readonly ISiteRepository _repository;
        private readonly IMapper _mapper;
        private readonly IdentityHttpClient _identityClient;

        public SiteService(
            ISiteRepository repository,
            IMapper mapper,
            IdentityHttpClient identityClient)
        {
            _repository = repository;
            _mapper = mapper;
            _identityClient = identityClient;
        }

        public async Task<IEnumerable<SiteDto>> GetAllAsync()
        {
            var sites = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<SiteDto>>(sites).ToList();
            return await HydratePINamesAsync(dtos);
        }

        public async Task<IEnumerable<SiteDto>> GetAllScopedAsync(
            List<int>? scopedStudyIds, List<int>? scopedSiteIds)
        {
            var sites = await _repository.GetAllScopedAsync(scopedStudyIds, scopedSiteIds);
            var dtos = _mapper.Map<IEnumerable<SiteDto>>(sites).ToList();
            return await HydratePINamesAsync(dtos);
        }

        public async Task<IEnumerable<SiteDto>> GetByStudyIDAsync(int studyId)
        {
            var sites = await _repository.GetByStudyIDAsync(studyId);
            var dtos = _mapper.Map<IEnumerable<SiteDto>>(sites).ToList();
            return await HydratePINamesAsync(dtos);
        }

        public async Task<SiteDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return null;

            var dto = _mapper.Map<SiteDto>(item);
            var user = await _identityClient.GetUserByIdAsync(item.PIUserID);
            return dto with { PIName = user?.Name ?? string.Empty };
        }

        public async Task<SiteDto> CreateAsync(CreateSiteDto dto)
        {
            // Validate PI via Identity service
            var isValid = await _identityClient.IsValidInvestigatorAsync(dto.PIUserID);
            if (!isValid)
                throw new InvalidOperationException(
                    $"PIUserID {dto.PIUserID} is not a valid Active Investigator/Admin user.");

            var user = await _identityClient.GetUserByIdAsync(dto.PIUserID);
            var piName = user?.Name ?? string.Empty;

            var site = _mapper.Map<Site>(dto);
            site.CreatedAt = DateTime.UtcNow;
            var created = await _repository.CreateAsync(site);

            var result = _mapper.Map<SiteDto>(created);
            return result with { PIName = piName };
        }

        public async Task<SiteDto?> UpdateAsync(int id, UpdateSiteDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            // If PIUserID changed, revalidate
            if (existing.PIUserID != dto.PIUserID)
            {
                var isValid = await _identityClient.IsValidInvestigatorAsync(dto.PIUserID);
                if (!isValid)
                    throw new InvalidOperationException(
                        $"PIUserID {dto.PIUserID} is not a valid Active Investigator/Admin user.");
            }

            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
            var updated = await _repository.UpdateAsync(existing);

            var user = await _identityClient.GetUserByIdAsync(updated.PIUserID);
            var result = _mapper.Map<SiteDto>(updated);
            return result with { PIName = user?.Name ?? string.Empty };
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);

        // ----- helpers -----

        /// <summary>
        /// Dedupe unique PI IDs to avoid N+1 calls when listing many sites.
        /// </summary>
        private async Task<IEnumerable<SiteDto>> HydratePINamesAsync(List<SiteDto> dtos)
        {
            if (dtos.Count == 0) return dtos;

            var uniquePIIds = dtos.Select(d => d.PIUserID).Distinct().ToList();
            var nameMap = new Dictionary<int, string>();

            foreach (var piId in uniquePIIds)
            {
                var user = await _identityClient.GetUserByIdAsync(piId);
                nameMap[piId] = user?.Name ?? string.Empty;
            }

            return dtos.Select(d => d with { PIName = nameMap[d.PIUserID] });
        }
    }
}