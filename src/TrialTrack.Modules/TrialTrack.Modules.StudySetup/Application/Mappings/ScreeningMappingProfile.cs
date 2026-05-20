using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Domain.Entities;

namespace TrialTrack.Modules.StudySetup.Application.Mappings
{
	public class ScreeningMappingProfile : Profile
	{
		public ScreeningMappingProfile()
		{
			// Screening
			CreateMap<Screening, ScreeningDto>()
				.ConstructUsing(src => new ScreeningDto(
					src.Id,
					src.CandidateID,
					src.StudyID,
					src.SiteID,
					src.VisitDate,
					src.AssessorUserID,
					src.Status.ToString(),
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateScreeningDto, Screening>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Study, opt => opt.Ignore())
				.ForMember(dest => dest.Site, opt => opt.Ignore())
				.ForMember(dest => dest.CriterionChecks, opt => opt.Ignore())
				.ForMember(dest => dest.EligibilityDecision, opt => opt.Ignore());

			CreateMap<UpdateScreeningDto, Screening>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CandidateID, opt => opt.Ignore())
				.ForMember(dest => dest.StudyID, opt => opt.Ignore())
				.ForMember(dest => dest.SiteID, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Study, opt => opt.Ignore())
				.ForMember(dest => dest.Site, opt => opt.Ignore())
				.ForMember(dest => dest.CriterionChecks, opt => opt.Ignore())
				.ForMember(dest => dest.EligibilityDecision, opt => opt.Ignore());

			// EligibilityDecision
			CreateMap<EligibilityDecision, EligibilityDecisionDto>()
				.ConstructUsing(src => new EligibilityDecisionDto(
					src.Id,
					src.ScreeningID,
					src.InvestigatorID,
					src.Decision.ToString(),
					src.Reason,
					src.DecidedDate,
					src.SignatureRef,
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateEligibilityDecisionDto, EligibilityDecision>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Screening, opt => opt.Ignore());

			CreateMap<UpdateEligibilityDecisionDto, EligibilityDecision>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.ScreeningID, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Screening, opt => opt.Ignore());

			// CriterionCheck
			CreateMap<CriterionCheck, CriterionCheckDto>()
				.ConstructUsing(src => new CriterionCheckDto(
					src.Id,
					src.ScreeningID,
					src.RuleID,
					src.Result.ToString(),
					src.EvidenceJSON,
					src.CheckedDate,
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateCriterionCheckDto, CriterionCheck>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Screening, opt => opt.Ignore())
				.ForMember(dest => dest.EligibilityRule, opt => opt.Ignore());

			CreateMap<UpdateCriterionCheckDto, CriterionCheck>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.ScreeningID, opt => opt.Ignore())
				.ForMember(dest => dest.RuleID, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Screening, opt => opt.Ignore())
				.ForMember(dest => dest.EligibilityRule, opt => opt.Ignore());
		}
	}
}
