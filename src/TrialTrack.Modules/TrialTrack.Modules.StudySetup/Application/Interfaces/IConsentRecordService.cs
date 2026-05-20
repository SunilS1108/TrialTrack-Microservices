using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts.Consent;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IConsentRecordService
	{

		Task<IEnumerable<ConsentRecord>> GetConsentRecords(int studyId, int candidateId);
		Task AddConsentRecord(ConsentRecord record);
		Task UpdateConsentRecord(ConsentRecord record, ConsentStatus? statusOverride = null);
		Task<bool> WithdrawConsentRecord(int consentId);
		Task<ConsentRecordWithCandidateDto?> GetConsentRecordWithCandidateAsync(int studyId, int candidateId);
		Task<IEnumerable<ConsentRecord>> GetConsentRecordsByStudy(int studyId);

	}
}
