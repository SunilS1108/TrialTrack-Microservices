using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts.Consent;
using TrialTrack.Modules.StudySetup.Application.Interface;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class ConsentRecordService : IConsentRecordService
	{
		private readonly IConsentRecordRepository _repository;
		private readonly RecruitmentHttpClient _recruitmentClient;

		public ConsentRecordService(
			IConsentRecordRepository repository,
			RecruitmentHttpClient recruitmentClient)
		{
			_repository = repository;
			_recruitmentClient = recruitmentClient;
		}

		public async Task<IEnumerable<ConsentRecord>> GetConsentRecordsByStudy(int studyId)=> await _repository.GetConsentRecordsByStudy(studyId);

		public async Task<IEnumerable<ConsentRecord>> GetConsentRecords(int studyId, int candidateId)
			=> await _repository.GetConsentRecords(studyId, candidateId);

		public async Task AddConsentRecord(ConsentRecord record)
		{
			record.Status = SharedKernel.Enums.Enum.ConsentStatus.Valid;
			record.CreatedAt = DateTime.UtcNow;
			await _repository.AddConsentRecord(record);
		}

		public async Task UpdateConsentRecord(ConsentRecord record, ConsentStatus? statusOverride = null)
		{
			var existing = await _repository.GetById(record.Id);
			if (existing == null)
				throw new InvalidOperationException($"ConsentRecord with ID '{record.Id}' not found.");

			existing.CandidateID  = record.CandidateID;
			existing.StudyID      = record.StudyID;
			existing.ConsentVerID = record.ConsentVerID;
			existing.Method       = record.Method;
			existing.SignedDate   = record.SignedDate;
			existing.Signer       = record.Signer;
			existing.DocumentURI  = record.DocumentURI;
			if (statusOverride.HasValue)
				existing.Status = statusOverride.Value;
			existing.UpdatedAt = DateTime.UtcNow;

			await _repository.UpdateConsentRecord(existing);
		}

		public async Task<bool> WithdrawConsentRecord(int consentId)
		{
			var withdrawn = await _repository.WithdrawConsentRecord(consentId);
			if (!withdrawn)
				throw new InvalidOperationException($"ConsentRecord with ID '{consentId}' not found.");
			return withdrawn;
		}



		//public IEnumerable<ConsentRecord> GetConsentRecordsForNotifications()
  //          => _repository.GetConsentRecordsForNotifications();



		
		public async Task<ConsentRecordWithCandidateDto?> GetConsentRecordWithCandidateAsync(int studyId, int candidateId)
		{
			var record = await _repository.GetConsentRecord(studyId, candidateId);
			if (record == null) return null;

			var candidate = await _recruitmentClient.GetCandidateSimpleAsync(candidateId);

			return new ConsentRecordWithCandidateDto
			{
				ConsentID = record.Id,
				CandidateID = record.CandidateID,
				CandidateName = candidate?.Name ?? "Unknown",
				StudyID = record.StudyID,
				Method = record.Method.ToString(),
				Status = record.Status.ToString()
			};
		}
	}

}

