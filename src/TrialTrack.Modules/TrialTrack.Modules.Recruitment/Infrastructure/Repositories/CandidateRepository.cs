using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using TrialTrack.Modules.Recruitment.Infrastructure;


namespace TrialTrack.Modules.Recruitment.Infrastructure.Repositories
{
	public class CandidateRepository : ICandidateRepository
	{
		private readonly RecruitmentDbContext _context;
		public CandidateRepository(RecruitmentDbContext context)
		{
			_context = context;
		}
		public async Task AddAsync(Candidate candidate)
		{
			await _context.Candidates.AddAsync(candidate);
			await _context.SaveChangesAsync();
		}
		public async Task<Candidate> GetByPhoneAndDob(string phone, DateTime dob)
		{
			return await _context.Candidates.FirstOrDefaultAsync(x => x.ContactInfo == phone && x.DOB == dob);
		}
		public async Task<List<Candidate>> GetAllAsync()
		{
			return await _context.Candidates.Include(c => c.Campaign).ToListAsync();
		}
		public async Task<List<Candidate>> GetAllScopedAsync(List<int>? studyIds)
		{
			var query = _context.Candidates.Include(c => c.Campaign).AsQueryable();
			if (studyIds != null)
			{
				if (studyIds.Count == 0) return new List<Candidate>();
				query = query.Where(c => studyIds.Contains(c.StudyID));
			}
			return await query.ToListAsync();
		}
		public async Task<Candidate> GetByIdAsync(int id)
		{
			return await _context.Candidates.Include(c => c.Campaign).FirstOrDefaultAsync(x => x.Id == id);
		}
		public async Task UpdateAsync(Candidate candidate){
  	_context.Candidates.Update(candidate);
			await _context.SaveChangesAsync();
		}
		public async Task DeleteAsync(Candidate candidate)
		{
			_context.Candidates.Remove(candidate);
			await _context.SaveChangesAsync();
		}
	}

}
