using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IRandomizationRefService
	{
		Task<IEnumerable<RandomizationRef>> GetRandomizations(int studyId);
		Task<RandomizationRef?> GetRandomization(int randId);
		Task<RandomizationRef> RandomizeSubject(int studyId, int subjectId, int blockSize, List<int> arms, string performedBy);
		Task UpdateRandomization(RandomizationRef rand);
		Task<bool> DeleteRandomization(int randId);
	}
}
