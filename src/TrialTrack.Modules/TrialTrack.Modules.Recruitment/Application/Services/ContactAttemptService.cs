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
	public class ContactAttemptService : IContactAttemptService
	{
		private readonly IContactAttemptRepository _repository;
		private readonly ICandidateRepository _candidateRepository;

		public ContactAttemptService(
			IContactAttemptRepository repository,
			ICandidateRepository candidateRepository)
		{
			_repository = repository;
			_candidateRepository = candidateRepository;
		}

		public async Task AddAttempt(CreateContactAttemptRequest request)
		{
			var attempt = new ContactAttempt
			{
				CandidateID = request.CandidateID,
				Channel = request.Channel,
				Outcome = request.Outcome,
				Notes = request.Notes,
				AttemptDate = DateTime.UtcNow
			};

			await _repository.AddAsync(attempt);
		}

		public async Task<List<ContactAttempt>> GetAttempts(int candidateId)
		{
			return await _repository.GetByCandidateIdAsync(candidateId);
		}

		// Scoped: filter via Candidate → StudyID
		public async Task<List<ContactAttempt>> GetAllAttempts(List<int>? scopedStudyIds)
		{
			if (scopedStudyIds == null)
			{
				return await _repository.GetAllAsync();
			}

			if (scopedStudyIds.Count == 0) return new List<ContactAttempt>();

			var candidates = await _candidateRepository.GetAllScopedAsync(scopedStudyIds);
			var candidateIds = candidates.Select(c => c.Id).ToList();
			if (candidateIds.Count == 0) return new List<ContactAttempt>();

			return await _repository.GetAllByCandidateIdsAsync(candidateIds);
		}
	}

}
