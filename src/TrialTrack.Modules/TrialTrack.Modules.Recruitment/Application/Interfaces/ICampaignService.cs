using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Modules.Recruitment.Application.DTOs;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface ICampaignService
	{
	Task CreateCampaignAsync(CreateCampaignRequest request);
	Task<List<CampaignResponseDto>> GetCampaigns(List<int>? scopedStudyIds);
	Task<CampaignResponseDto> GetCampaignByIdAsync(int id);
	Task UpdateCampaignAsync(int id, UpdateCampaignRequest request);
	Task DeleteCampaignAsync(int id);

	//Task<List<Campaign>> GetCampaigns();

    Task<IEnumerable<CampaignNotificationDto>> GetForNotificationsAsync();

	}
}
