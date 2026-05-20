using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Application.Interface;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
	public class ConsentRecordRepository : IConsentRecordRepository
	{
		private readonly StudySetupDbContext _context;

		public ConsentRecordRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<ConsentRecord?> GetConsentRecord(int studyId, int candidateId)
			=> await _context.ConsentRecords
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.StudyID == studyId && r.CandidateID == candidateId);

		public async Task<ConsentRecord?> GetById(int consentId)
			=> await _context.ConsentRecords
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.Id == consentId);

		public async Task<IEnumerable<ConsentRecord>> GetConsentRecords(int studyId, int candidateId)
			=> await _context.ConsentRecords
				.AsNoTracking()
				.Where(r => r.StudyID == studyId && r.CandidateID == candidateId)
				.OrderByDescending(r => r.SignedDate)
				.ToListAsync();

		public async Task<IEnumerable<ConsentRecord>> GetConsentRecordsByStudy(int studyId)
			=> await _context.ConsentRecords
				.AsNoTracking()
				.Where(r => r.StudyID == studyId)
				.OrderBy(r => r.CandidateID)
				.ToListAsync();

		public async Task<ConsentRecord> AddConsentRecord(ConsentRecord record)
		{
			_context.ConsentRecords.Add(record);
			await _context.SaveChangesAsync();
			return record;
		}

		public async Task<ConsentRecord> UpdateConsentRecord(ConsentRecord record)
		{
			_context.ConsentRecords.Update(record);
			await _context.SaveChangesAsync();
			return record;
		}

		public async Task<bool> WithdrawConsentRecord(int consentId)
		{
			var record = await _context.ConsentRecords.FindAsync(consentId);
			if (record == null) return false;
			record.Status = SharedKernel.Enums.Enum.ConsentStatus.Withdrawn;
			await _context.SaveChangesAsync();
			return true;
		}

		public IEnumerable<ConsentRecord> GetConsentRecordsForNotifications()
		{
			return _context.ConsentRecords
				.Where(r => r.Status == ConsentStatus.Expired
						 || r.Status == ConsentStatus.Withdrawn)
				.ToList();
		}


	}
}
