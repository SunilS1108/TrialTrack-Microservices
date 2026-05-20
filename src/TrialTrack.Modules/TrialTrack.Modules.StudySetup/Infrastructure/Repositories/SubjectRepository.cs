using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{
	public class SubjectRepository : ISubjectRepository
	{
		private readonly StudySetupDbContext _context;

		public SubjectRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<Subject?> GetById(int subjectId)
			=> await _context.Subjects
				.AsNoTracking()
				.FirstOrDefaultAsync(s => s.Id == subjectId);

		public async Task<IEnumerable<Subject>> GetByStudy(int studyId)
			=> await _context.Subjects
				.AsNoTracking()
				.Where(s => s.StudyID == studyId)
				.OrderBy(s => s.SubjectCode)
				.ToListAsync();

		public async Task<IEnumerable<Subject>> GetByStudyAndSite(int studyId, int siteId)
			=> await _context.Subjects
				.AsNoTracking()
				.Where(s => s.StudyID == studyId && s.SiteID == siteId)
				.OrderBy(s => s.SubjectCode)
				.ToListAsync();

		public async Task Add(Subject subject)
		{
			_context.Subjects.Add(subject);
			await _context.SaveChangesAsync();
		}

		public async Task Update(Subject subject)
		{
			_context.Subjects.Update(subject);
			await _context.SaveChangesAsync();
		}

		public async Task<bool> Delete(int subjectId)
		{
			var subject = await _context.Subjects.FindAsync(subjectId);
			if (subject == null) return false;
			_context.Subjects.Remove(subject);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<Dictionary<int, int>> GetPiUserIdsForSubjectsAsync(List<int> subjectIds)
		{
			var query = from sub in _context.Subjects
						join site in _context.Sites on sub.SiteID equals site.Id
						where subjectIds.Contains(sub.Id)
						select new { sub.Id, site.PIUserID };

			return await query.ToDictionaryAsync(x => x.Id, x => x.PIUserID);
		}

		public async Task<IEnumerable<Subject>> GetAllScopedAsync(List<int>? studyIds, List<int>? siteIds)
		{
			var q = _context.Subjects.AsNoTracking().AsQueryable();
			if (studyIds != null)
			{
				if (studyIds.Count == 0) return Enumerable.Empty<Subject>();
				q = q.Where(s => studyIds.Contains(s.StudyID));
			}
			if (siteIds != null)
			{
				if (siteIds.Count == 0) return Enumerable.Empty<Subject>();
				q = q.Where(s => siteIds.Contains(s.SiteID));
			}
			return await q.OrderBy(s => s.SubjectCode).ToListAsync();
		}

		public async Task<IEnumerable<Subject>> GetAllAsync()
			=> await _context.Subjects
				.AsNoTracking()
				.ToListAsync();
	}
}