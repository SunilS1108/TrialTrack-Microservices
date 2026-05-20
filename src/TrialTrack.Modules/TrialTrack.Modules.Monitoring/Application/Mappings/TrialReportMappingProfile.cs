using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TrialTrack.Modules.Monitoring.Application.Mappings
{
	public class TrialReportMappingProfile : Profile
	{
		public TrialReportMappingProfile()
		{
			// TrialReport
			CreateMap<TrialReport, TrialReportDto>()
				.ConstructUsing(src => new TrialReportDto(
					src.Id,
					src.Scope,
					src.MetricsJSON,
					src.GeneratedDate,
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateTrialReportDto, TrialReport>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

			CreateMap<UpdateTrialReportDto, TrialReport>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
		}
	}
}
