using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class RandomizationRefService : IRandomizationRefService
	{
		private readonly IRandomizationRefRepository _repository;
		private readonly Random _rng = new Random();

		public RandomizationRefService(IRandomizationRefRepository repository)
		{
			_repository = repository;
		}

		public async Task<IEnumerable<RandomizationRef>> GetRandomizations(int studyId)
			=> await _repository.GetByStudy(studyId);

		public async Task<RandomizationRef?> GetRandomization(int randId)
			=> await _repository.GetById(randId);

		public async Task<RandomizationRef> RandomizeSubject(
			int studyId,
			int subjectId,
			int blockSize,
			List<int> arms,
			string performedBy)
		{
			if (arms == null || arms.Count == 0)
				throw new ArgumentException("At least one arm must be provided.");

			if (blockSize % arms.Count != 0)
				throw new ArgumentException("Block size must be divisible by number of arms.");

			var block = new List<int>();
			foreach (var arm in arms)
			{
				for (int i = 0; i < blockSize / arms.Count; i++)
				{
					block.Add(arm);
				}
			}

			block = block.OrderBy(x => _rng.Next()).ToList();

			int assignedArm = block.First();

			var randRef = new RandomizationRef
			{
				StudyID = studyId,
				SubjectID = subjectId,
				ArmID = assignedArm,
				Method = RandomizationMethod.Block,
				SequenceRef = string.Join(",", block),
				AllocatedDate = DateTime.UtcNow,
				PerformedBy = performedBy,
				EvidenceURI = $"audit://randomization/{Guid.NewGuid()}",
				CreatedAt = DateTime.UtcNow
			};

			return await _repository.Add(randRef);
		}

		public async Task UpdateRandomization(RandomizationRef rand)
		{
			var existing = await _repository.GetById(rand.Id);
			if (existing == null)
				throw new InvalidOperationException($"RandomizationRef with ID '{rand.Id}' not found.");

			rand.UpdatedAt = DateTime.UtcNow;
			await _repository.Update(rand);
		}

		public async Task<bool> DeleteRandomization(int randId)
		{
			var deleted = await _repository.Delete(randId);
			if (!deleted)
				throw new InvalidOperationException($"RandomizationRef with ID '{randId}' not found.");
			return deleted;
		}
	}
}