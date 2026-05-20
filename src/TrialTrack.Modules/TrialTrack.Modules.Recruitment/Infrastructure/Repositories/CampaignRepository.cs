using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using TrialTrack.Modules.Recruitment.Infrastructure;

public class CampaignRepository : ICampaignRepository
{
	private readonly RecruitmentDbContext _context;

	public CampaignRepository(RecruitmentDbContext context)
	{
		_context = context;
	}

	public async Task AddAsync(Campaign campaign)
	{
		_context.Campaigns.Add(campaign);
		await _context.SaveChangesAsync();
	}

	public async Task<List<Campaign>> GetAllAsync()
	{
		return await _context.Campaigns.Include(c => c.Candidates).ToListAsync();
	}

	public async Task<List<Campaign>> GetAllScopedAsync(List<int>? studyIds)
	{
		var query = _context.Campaigns.Include(c => c.Candidates).AsQueryable();
		if (studyIds != null)
		{
			if (studyIds.Count == 0) return new List<Campaign>();
			query = query.Where(c => studyIds.Contains(c.StudyID));
		}
		return await query.ToListAsync();
	}

	public async Task<Campaign?> GetByIdAsync(int id)
	{
		return await _context.Campaigns.Include(c => c.Candidates).FirstOrDefaultAsync(c => c.Id == id);
	}

	public async Task UpdateAsync(Campaign campaign)
	{
		_context.Campaigns.Update(campaign);
		await _context.SaveChangesAsync();
	}

	public async Task DeleteAsync(Campaign campaign)
	{
		_context.Campaigns.Remove(campaign);
		await _context.SaveChangesAsync();
	}
}

