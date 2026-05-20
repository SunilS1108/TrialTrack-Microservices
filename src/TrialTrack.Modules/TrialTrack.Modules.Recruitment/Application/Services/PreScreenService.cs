using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Services
{
	public class PreScreenService : IPreScreenService
	{
		private readonly IPreScreenRepository _repository;
		private readonly ICandidateRepository _candidateRepository;

		public PreScreenService(
			IPreScreenRepository repository,
			ICandidateRepository candidateRepository)
		{
			_repository = repository;
			_candidateRepository = candidateRepository;
		}

		public async Task AddPreScreen(CreatePreScreenRequest request)
		{
			
			var candidate = await _candidateRepository.GetByIdAsync(request.CandidateID);

			if (candidate == null)
				throw new Exception("Candidate not found");

			var preScreen = new PreScreen
			{
				CandidateID = request.CandidateID,
				QuestionnaireJSON = request.QuestionnaireJSON,
				Score = request.Score,
				Result = request.Result,
				AssessedDate = DateTime.UtcNow
			};

			await _repository.AddAsync(preScreen);
		}

		public async Task<List<PreScreen>> GetPreScreens(int candidateId)
		{
			return await _repository.GetByCandidateIdAsync(candidateId);
		}
		public async Task<List<PreScreen>> GetAllPreScreens(List<int>? scopedStudyIds)
		{
			if (scopedStudyIds == null)
			{
				return await _repository.GetAllAsync();
			}

			if (scopedStudyIds.Count == 0) return new List<PreScreen>();

			var candidates = await _candidateRepository.GetAllScopedAsync(scopedStudyIds);
			var candidateIds = candidates.Select(c => c.Id).ToList();
			if (candidateIds.Count == 0) return new List<PreScreen>();

			return await _repository.GetAllByCandidateIdsAsync(candidateIds);
		}
	}
}
