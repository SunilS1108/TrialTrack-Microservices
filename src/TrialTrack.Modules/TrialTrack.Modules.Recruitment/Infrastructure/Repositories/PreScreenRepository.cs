using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Infrastructure.Repositories
{
	public class PreScreenRepository : IPreScreenRepository
	{
		private readonly RecruitmentDbContext _context;

		public PreScreenRepository(RecruitmentDbContext context)
		{
			_context = context;
		}

		public async Task AddAsync(PreScreen preScreen)
		{
			_context.PreScreens.Add(preScreen);
			await _context.SaveChangesAsync();
		}

		public async Task<List<PreScreen>> GetByCandidateIdAsync(int candidateId)
		{
			return await _context.PreScreens
				.Where(x => x.CandidateID == candidateId)
				.ToListAsync();
		}
		public async Task<List<PreScreen>> GetAllAsync()
			=> await _context.PreScreens
				.AsNoTracking()
				.ToListAsync();

		public async Task<List<PreScreen>> GetAllByCandidateIdsAsync(List<int> candidateIds)
		{
			if (candidateIds == null || candidateIds.Count == 0)
				return new List<PreScreen>();
			return await _context.PreScreens
				.AsNoTracking()
				.Where(x => candidateIds.Contains(x.CandidateID))
				.ToListAsync();
		}
	}
}
