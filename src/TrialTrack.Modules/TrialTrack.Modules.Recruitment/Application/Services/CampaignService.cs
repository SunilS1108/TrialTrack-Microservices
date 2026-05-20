using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Application.Services
{
	public class CampaignService : ICampaignService
	{
		private readonly ICampaignRepository _repository;
		private readonly HttpClient _http;
		private readonly IHttpContextAccessor _httpContext;

		public CampaignService(ICampaignRepository repository, HttpClient http, IHttpContextAccessor httpContext)
		{
			_repository = repository;
			_http = http;
			_httpContext = httpContext;
		}

		private void AttachAuthHeader()
		{
			var auth = _httpContext.HttpContext?.Request.Headers["Authorization"]
				.ToString();
			if (!string.IsNullOrWhiteSpace(auth) && auth.StartsWith("Bearer "))
			{
				var token = auth.Substring("Bearer ".Length).Trim();
				_http.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", token);
			}
		}

		public async Task CreateCampaignAsync(CreateCampaignRequest request)
		{
			if (request.StudyId == 0)
				throw new Exception("StudyId is required");

			var campaign = new Campaign
			{
				StudyID = request.StudyId,
				Name = request.Name,
				Channel = Enum.Parse<CampaignChannel>(request.Channel),
				StartDate = request.StartDate,
				EndDate = request.EndDate,
				Status = "Active"
			};

			await _repository.AddAsync(campaign);

			// Immediately notify Monitoring after campaign is created
			await NotifyMonitoringAsync(campaign.Name, request.StudyId);
		}

		private async Task NotifyMonitoringAsync(string campaignName, int studyId)
		{
			try
			{
				var notifications = new[]
				{
					new
					{
						UserID      = 1,
						SubjectID   = (int?)null,
						Message     = $"New campaign '{campaignName}' created for Study {studyId}",
						Category    = "Recruitment",
						Status      = "Unread",
						CreatedDate = DateTime.UtcNow
					},
					new
					{
						UserID      = 2,
						SubjectID   = (int?)null,
						Message     = $"New campaign '{campaignName}' created for Study {studyId}",
						Category    = "Recruitment",
						Status      = "Unread",
						CreatedDate = DateTime.UtcNow
					}
				};

				AttachAuthHeader();
				await _http.PostAsJsonAsync("/api/notifications/bulk-create", notifications);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[Notification] Failed to notify Monitoring: {ex.Message}");
			}
		}

		public async Task<List<CampaignResponseDto>> GetCampaigns(List<int>? scopedStudyIds)
		{
			var campaigns = await _repository.GetAllScopedAsync(scopedStudyIds);
			return campaigns.Select(ToDto).ToList();
		}

		public async Task<CampaignResponseDto> GetCampaignByIdAsync(int id)
		{
			var campaign = await _repository.GetByIdAsync(id);
			if (campaign == null) throw new Exception("Campaign not found");
			return ToDto(campaign);
		}

		public async Task UpdateCampaignAsync(int id, UpdateCampaignRequest request)
		{
			var campaign = await _repository.GetByIdAsync(id);
			if (campaign == null) throw new Exception("Campaign not found");

			campaign.Name = request.Name;
			campaign.Channel = Enum.Parse<CampaignChannel>(request.Channel);
			campaign.StartDate = request.StartDate;
			campaign.EndDate = request.EndDate;
			campaign.Status = request.Status;

			await _repository.UpdateAsync(campaign);
		}

		public async Task DeleteCampaignAsync(int id)
		{
			var campaign = await _repository.GetByIdAsync(id);
			if (campaign == null) throw new Exception("Campaign not found");
			await _repository.DeleteAsync(campaign);
		}

		private static CampaignResponseDto ToDto(Campaign c) => new CampaignResponseDto
		{
			CampaignId = c.Id,
			StudyId = c.StudyID,
			Name = c.Name,
			Channel = c.Channel.ToString(),
			StartDate = c.StartDate,
			EndDate = c.EndDate,
			Status = c.Status,
			CandidateCount = c.Candidates.Count
		};

		public async Task<IEnumerable<CampaignNotificationDto>> GetForNotificationsAsync()
		{
			var campaigns = await _repository.GetAllAsync();

			return campaigns
				.Where(c => c.Status == "New" || c.Status == "Active")
				.Select(c => new CampaignNotificationDto
				{
					CampaignID = c.Id,
					StudyID = c.StudyID,
					CampaignName = c.Name,
					Status = c.Status,
					AssignedRole = "Recruiter"
				}).ToList();
		}
	}
}