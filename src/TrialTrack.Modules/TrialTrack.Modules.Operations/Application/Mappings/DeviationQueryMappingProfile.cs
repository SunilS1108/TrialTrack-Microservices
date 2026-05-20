using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Mappings
{
	public class DeviationQueryMappingProfile : Profile
	{
		public DeviationQueryMappingProfile()
		{
			// Deviation
			CreateMap<Deviation, DeviationDto>()
				.ConstructUsing(src => new DeviationDto(
					src.Id,
					src.SubjectID,
					src.VisitID,
					src.Type.ToString(),
					src.Description,
					src.Impact.ToString(),
					src.Date,
					src.ReportedBy,
					src.Status.ToString(),
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateDeviationDto, Deviation>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Visit, opt => opt.Ignore());

			CreateMap<UpdateDeviationDto, Deviation>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.SubjectID, opt => opt.Ignore())
				.ForMember(dest => dest.VisitID, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Visit, opt => opt.Ignore());

			// DataQuery
			CreateMap<DataQuery, DataQueryDto>()
				.ConstructUsing(src => new DataQueryDto(
					src.Id,
					src.SubjectID,
					src.VisitID,
					src.FieldRef,
					src.Question,
					src.RaisedBy,
					src.RaisedDate,
					src.Response,
					src.RespondedBy,
					src.RespondedDate,
					src.Status.ToString(),
					src.CreatedAt,
					src.UpdatedAt
				));

			CreateMap<CreateDataQueryDto, DataQuery>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.Response, opt => opt.Ignore())
				.ForMember(dest => dest.RespondedBy, opt => opt.Ignore())
				.ForMember(dest => dest.RespondedDate, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Visit, opt => opt.Ignore());

			CreateMap<UpdateDataQueryDto, DataQuery>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.SubjectID, opt => opt.Ignore())
				.ForMember(dest => dest.VisitID, opt => opt.Ignore())
				.ForMember(dest => dest.FieldRef, opt => opt.Ignore())
				.ForMember(dest => dest.Question, opt => opt.Ignore())
				.ForMember(dest => dest.RaisedBy, opt => opt.Ignore())
				.ForMember(dest => dest.RaisedDate, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.Visit, opt => opt.Ignore());
		}
	}
}
