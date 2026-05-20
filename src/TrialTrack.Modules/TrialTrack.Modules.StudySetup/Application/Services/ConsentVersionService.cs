using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class ConsentVersionService : IConsentVersionService
	{
		private readonly IConsentVersionRepository _repository;

		public ConsentVersionService(IConsentVersionRepository repository)
		{
			_repository = repository;
		}

		public async Task<IEnumerable<ConsentVersion>> GetConsentVersions(int studyId)
			=> await _repository.GetConsentVersions(studyId);

		public async Task AddConsentVersion(ConsentVersion version)
		{
			if (await _repository.VersionNoExistsAsync(version.StudyID, version.VersionNo))
				throw new InvalidOperationException(
					$"VersionNo '{version.VersionNo}' already exists for this study.");

			var existing = await _repository.GetConsentVersions(version.StudyID);
			foreach (var v in existing)
			{
				if (v.Status == "Active")
				{
					v.Status = "Retired";
					await _repository.UpdateConsentVersion(v);
				}
			}

			version.Status = "Active";
			version.CreatedAt = DateTime.UtcNow;
			await _repository.AddConsentVersion(version);
		}

		public async Task UpdateConsentVersion(ConsentVersion version)
		{
			var existing = await _repository.GetById(version.Id);
			if (existing == null)
				throw new InvalidOperationException($"ConsentVersion with ID '{version.Id}' not found.");

			if (version.EffectiveTo <= version.EffectiveFrom)
				throw new InvalidOperationException("EffectiveTo must be after EffectiveFrom.");

			version.UpdatedAt = DateTime.UtcNow;
			await _repository.UpdateConsentVersion(version);
		}

		public async Task RetireConsentVersion(int versionId)
		{
			var retired = await _repository.RetireConsentVersion(versionId);
			if (!retired)
				throw new InvalidOperationException($"ConsentVersion with ID '{versionId}' not found.");
		}
	}
}
