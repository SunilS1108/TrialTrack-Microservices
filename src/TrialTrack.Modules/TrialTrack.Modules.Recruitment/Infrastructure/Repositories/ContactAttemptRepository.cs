using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Infrastructure.Repositories
{
	public class ContactAttemptRepository : IContactAttemptRepository
	{
		private readonly RecruitmentDbContext _context;

		public ContactAttemptRepository(RecruitmentDbContext context)
		{
			_context = context;
		}

		public async Task AddAsync(ContactAttempt attempt)
		{
			_context.ContactAttempts.Add(attempt);
			await _context.SaveChangesAsync();
		}

		public async Task<List<ContactAttempt>> GetByCandidateIdAsync(int candidateId)
		{
			return await _context.ContactAttempts
				.Where(x => x.CandidateID == candidateId)
				.ToListAsync();
		}
		public async Task<List<ContactAttempt>> GetAllAsync()
			=> await _context.ContactAttempts
				.AsNoTracking()
				.ToListAsync();

		public async Task<List<ContactAttempt>> GetAllByCandidateIdsAsync(List<int> candidateIds)
		{
			if (candidateIds == null || candidateIds.Count == 0)
				return new List<ContactAttempt>();
			return await _context.ContactAttempts
				.AsNoTracking()
				.Where(x => candidateIds.Contains(x.CandidateID))
				.ToListAsync();
		}
	}
}
