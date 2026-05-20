using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Operations.Application.Services
{
    public class ConMedService : IConMedService
    {
        private readonly IConMedRepository _repo;
		private readonly EnrollmentHttpClient _enrollmentHttpClient;

		public ConMedService(IConMedRepository repo, EnrollmentHttpClient enrollmenthttpClient)
		{ 
			_repo = repo;
			_enrollmentHttpClient = enrollmenthttpClient;
		}

		public async Task<ConMed> CreateAsync(ConMedDTO.ConMedCreateRequest request)
        {
            var entity = new ConMed
            {
                SubjectID = request.SubjectID,
                DrugName = request.DrugName,
                Dose = (double)request.Dose,
                Unit = request.Unit,
                Frequency = request.Frequency,
                Route = request.Route,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Indication = request.Indication,
                Status = TrialTrack.SharedKernel.Enums.Enum.ConMedStatus.Active // default
            };

            return await _repo.AddAsync(entity);
        }

        public Task DeleteAsync(int id)
        {
            return _repo.DeleteAsync(id);
        }

        public Task<IEnumerable<ConMed>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public Task<ConMed?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }

        public Task<IEnumerable<ConMed>> GetBySubjectAsync(int subjectId)
        {
            return _repo.GetBySubjectAsync(subjectId);
        }


		public async Task<IEnumerable<ConMedSubjectDto>> GetAllWithSubjectAsync()
		{
			// 1. Get all ConMed records from OperationsDb
			var conMeds = await _repo.GetAllAsync();

			// 2. Fetch each unique Subject from StudySetup in parallel (one call per unique SubjectID)
			var subjectIds = conMeds.Select(c => c.SubjectID).Distinct();
			var subjects = await _enrollmentHttpClient.GetSubjectsForIdsAsync(subjectIds);

			// 3. Merge in memory — no further HTTP calls
			return conMeds.Select(c =>
			{
				subjects.TryGetValue(c.SubjectID, out var subject);
				return new ConMedSubjectDto
				{
					ConMedID = c.Id,
					SubjectID = c.SubjectID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					SubjectStatus = subject?.Status ?? "Unknown",
					DrugName = c.DrugName,
					Dose = c.Dose,
					Unit = c.Unit,
					Frequency = c.Frequency,
					Route = c.Route,
					Indication = c.Indication,
					StartDate = c.StartDate,
					EndDate = c.EndDate,
					Status = c.Status.ToString(),
					CreatedAt = c.CreatedAt,
					UpdatedAt = c.UpdatedAt
				};
			});
		}

		public async Task UpdateAsync(int id, ConMedDTO.ConMedUpdateRequest request)
        {
            var ent = await _repo.GetByIdAsync(id);
            if (ent == null) return;

            ent.SubjectID = request.SubjectID;
            ent.DrugName = request.DrugName;
            ent.Dose = (double)request.Dose;
            ent.Unit = request.Unit;
            ent.Frequency = request.Frequency;
            ent.Route = request.Route;
            ent.StartDate = request.StartDate;
            ent.EndDate = request.EndDate;
            ent.Indication = request.Indication;
            ent.Status = request.Status;
            ent.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(ent);
        }
	}
}
