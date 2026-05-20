using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class EligibilityDecisionService : IEligibilityDecisionService
	{
		private readonly IEligibilityDecisionRepository _repository;
		private readonly IMapper _mapper;

		public EligibilityDecisionService(IEligibilityDecisionRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		public async Task<IEnumerable<EligibilityDecisionDto>> GetAllAsync()
		{
			var decisions = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<EligibilityDecisionDto>>(decisions);
		}

		public async Task<EligibilityDecisionDto?> GetByIdAsync(int id)
		{
			var decision = await _repository.GetByIdAsync(id);
			if (decision == null) return null;
			return _mapper.Map<EligibilityDecisionDto>(decision);
		}

		public async Task<EligibilityDecisionDto?> GetByScreeningIDAsync(int screeningId)
		{
			var decision = await _repository.GetByScreeningIDAsync(screeningId);
			if (decision == null) return null;
			return _mapper.Map<EligibilityDecisionDto>(decision);
		}

		public async Task<EligibilityDecisionDto> CreateAsync(CreateEligibilityDecisionDto dto)
		{
			var decision = _mapper.Map<EligibilityDecision>(dto);
			decision.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(decision);
			return _mapper.Map<EligibilityDecisionDto>(created);
		}

		public async Task<EligibilityDecisionDto?> UpdateAsync(int id, UpdateEligibilityDecisionDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<EligibilityDecisionDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			return await _repository.DeleteAsync(id);
		}
	}
}
