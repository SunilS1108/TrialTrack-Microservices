using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Infrastructure.Repositories
{

	public class ScreeningRepository : IScreeningRepository
	{
		private readonly StudySetupDbContext _context;

		public ScreeningRepository(StudySetupDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Screening>> GetAllAsync()
		{
			return await _context.Screenings
				.AsNoTracking()
				.Include(s => s.Study)
				.Include(s => s.Site)
				.OrderByDescending(s => s.VisitDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<Screening>> GetByStudyIDAsync(int studyId)
		{
			return await _context.Screenings
				.AsNoTracking()
				.Where(s => s.StudyID == studyId)
				.Include(s => s.Site)
				.OrderByDescending(s => s.VisitDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<Screening>> GetBySiteIDAsync(int siteId)
		{
			return await _context.Screenings
				.AsNoTracking()
				.Where(s => s.SiteID == siteId)
				.Include(s => s.Study)
				.OrderByDescending(s => s.VisitDate)
				.ToListAsync();
		}

		public async Task<IEnumerable<Screening>> GetByCandidateIDAsync(int candidateId)
		{
			return await _context.Screenings
				.AsNoTracking()
				.Where(s => s.CandidateID == candidateId)
				.Include(s => s.Study)
				.Include(s => s.Site)
				.OrderByDescending(s => s.VisitDate)
				.ToListAsync();
		}

		public async Task<Screening?> GetByIdAsync(int id)
		{
			return await _context.Screenings
				.AsNoTracking()
				.Include(s => s.Study)
				.Include(s => s.Site)
				.FirstOrDefaultAsync(s => s.Id == id);
		}

		public async Task<Screening> CreateAsync(Screening screening)
		{
			_context.Screenings.Add(screening);
			await _context.SaveChangesAsync();
			return screening;
		}

		public async Task<Screening> UpdateAsync(Screening screening)
		{
			_context.Screenings.Update(screening);
			await _context.SaveChangesAsync();
			return screening;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var screening = await _context.Screenings.FindAsync(id);
			if (screening == null) return false;
			_context.Screenings.Remove(screening);
			await _context.SaveChangesAsync();
			return true;
		}
	}
}
