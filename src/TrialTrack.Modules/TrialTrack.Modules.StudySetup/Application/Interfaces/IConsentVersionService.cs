using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IConsentVersionService
	{
		Task<IEnumerable<ConsentVersion>> GetConsentVersions(int studyId);
		Task AddConsentVersion(ConsentVersion version);
		Task UpdateConsentVersion(ConsentVersion version);
		Task RetireConsentVersion(int versionId);
	}
}