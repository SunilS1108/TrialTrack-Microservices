using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interface
{
	public interface IConsentRecordRepository
	{
		Task<ConsentRecord?> GetConsentRecord(int studyId, int candidateId);
		Task<ConsentRecord?> GetById(int consentId);
		Task<IEnumerable<ConsentRecord>> GetConsentRecords(int studyId, int candidateId);
		Task<IEnumerable<ConsentRecord>> GetConsentRecordsByStudy(int studyId);
		Task<ConsentRecord> AddConsentRecord(ConsentRecord record);
		Task<ConsentRecord> UpdateConsentRecord(ConsentRecord record);
		Task<bool> WithdrawConsentRecord(int consentId);


		
	}
}