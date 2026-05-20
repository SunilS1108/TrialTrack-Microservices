using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IRandomizationRefRepository
	{
		Task<IEnumerable<RandomizationRef>> GetByStudy(int studyId);
		Task<RandomizationRef?> GetById(int randId);
		Task<RandomizationRef> Add(RandomizationRef rand);
		Task Update(RandomizationRef rand);
		Task<bool> Delete(int randId);
	}
}
