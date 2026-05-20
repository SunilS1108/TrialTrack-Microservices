using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TrialTrack.Contracts;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class CriterionCheckService : ICriterionCheckService
	{
		private readonly ICriterionCheckRepository _repository;
		private readonly IMapper _mapper;
		private readonly StudyScreeningHttpClient _screeningHttpClient;
		private readonly IScreeningRepository _screeningRepository;

		public CriterionCheckService(ICriterionCheckRepository repository, IMapper mapper, StudyScreeningHttpClient screeningHttpClient, IScreeningRepository screeningRepository)
		{
			_repository = repository;
			_mapper = mapper;
			_screeningHttpClient = screeningHttpClient;
			_screeningRepository = screeningRepository;
		}

		public async Task<IEnumerable<CriterionCheckDto>> GetAllAsync()
		{
			var checks = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<CriterionCheckDto>>(checks);
		}

		public async Task<IEnumerable<CriterionCheckDto>> GetByScreeningIDAsync(int screeningId)
		{
			var checks = await _repository.GetByScreeningIDAsync(screeningId);
			return _mapper.Map<IEnumerable<CriterionCheckDto>>(checks);
		}

		public async Task<IEnumerable<CriterionCheckDto>> GetByRuleIDAsync(int ruleId)
		{
			var checks = await _repository.GetByRuleIDAsync(ruleId);
			return _mapper.Map<IEnumerable<CriterionCheckDto>>(checks);
		}

		public async Task<CriterionCheckDto?> GetByIdAsync(int id)
		{
			var check = await _repository.GetByIdAsync(id);
			if (check == null) return null;
			return _mapper.Map<CriterionCheckDto>(check);
		}

		public async Task<CriterionCheckDto> CreateAsync(CreateCriterionCheckDto dto)
		{
			var check = _mapper.Map<CriterionCheck>(dto);
			check.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(check);
			return _mapper.Map<CriterionCheckDto>(created);
		}

		public async Task<CriterionCheckDto?> UpdateAsync(int id, UpdateCriterionCheckDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<CriterionCheckDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			return await _repository.DeleteAsync(id);
		}

		public async Task<IEnumerable<CriterionCheckWithRuleDto>>GetCriterionChecksWithRulesAsync(int screeningId)
		{
			var screening = await _screeningRepository
				.GetByIdAsync(screeningId);

			if (screening == null)
				return Enumerable
					.Empty<CriterionCheckWithRuleDto>();

			var checks = await _repository
				.GetByScreeningIDAsync(screeningId);

			var checkList = checks.ToList();

			if (checkList.Count == 0)
				return Enumerable
					.Empty<CriterionCheckWithRuleDto>();

			var rules = await _screeningHttpClient
				.GetEligibilityRulesByStudyAsync(
					screening.StudyID);

			var ruleLookup = rules
				.Where(r => r.RuleID > 0)
				.GroupBy(r => r.RuleID)
				.ToDictionary(
					g => g.Key,
					g => g.First());

			return checkList.Select(c =>
			{
				ruleLookup.TryGetValue(
					c.RuleID, out var rule);

				return new CriterionCheckWithRuleDto
				{
					CheckID = c.Id,
					ScreeningID = c.ScreeningID,
					RuleID = c.RuleID,
					Result = c.Result.ToString(),
					EvidenceJSON = c.EvidenceJSON
								   ?? string.Empty,
					CheckedDate = c.CheckedDate,
					RuleType = rule?.RuleType
									 ?? string.Empty,
					ExpressionJSON = rule?.ExpressionJSON
									 ?? string.Empty,
					Severity = rule?.Severity
									 ?? string.Empty,
					RuleStatus = rule?.Status
									 ?? string.Empty
				};
			});
		}

		public async Task<CriterionCheckWithRuleDto?>
			GetCriterionCheckWithRuleAsync(int checkId)
		{
			var check = await _repository
				.GetByIdAsync(checkId);

			if (check == null)
				return null;

			var rule = await _screeningHttpClient
				.GetEligibilityRuleByIdAsync(
					check.RuleID);

			
			return new CriterionCheckWithRuleDto
			{
				
				CheckID = check.Id,
				ScreeningID = check.ScreeningID,
				RuleID = check.RuleID,
				Result = check.Result.ToString(),
				EvidenceJSON = check.EvidenceJSON
							   ?? string.Empty,
				CheckedDate = check.CheckedDate,
				RuleType = rule?.RuleType
								 ?? string.Empty,
				ExpressionJSON = rule?.ExpressionJSON
								 ?? string.Empty,
				Severity = rule?.Severity
								 ?? string.Empty,
				RuleStatus = rule?.Status
								 ?? string.Empty
			};
		}

	}
}
