using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IConsentVersionRepository
	{
		Task<IEnumerable<ConsentVersion>> GetConsentVersions(int studyId);
		Task<ConsentVersion?> GetById(int versionId);
		Task<bool> VersionNoExistsAsync(int studyId, string versionNo);
		Task<ConsentVersion> AddConsentVersion(ConsentVersion version);
		Task<ConsentVersion> UpdateConsentVersion(ConsentVersion version);
		Task<bool> RetireConsentVersion(int versionId);
	}
}
