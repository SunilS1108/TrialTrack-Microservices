using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Mappings
{
    public class VisitMappingProfile : Profile
    {
        public VisitMappingProfile()
        {
            // VisitPlan
            CreateMap<VisitPlan, VisitPlanDto>()
                .ConstructUsing(v => new VisitPlanDto(
                    v.Id, v.StudyID, v.Name,
                    v.WindowStartDay, v.WindowEndDay,
                    v.RequiredFlag.ToString(),
                    v.CreatedAt, v.UpdatedAt));

            CreateMap<CreateVisitPlanDto, VisitPlan>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Visits, o => o.Ignore());

            CreateMap<UpdateVisitPlanDto, VisitPlan>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StudyID, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Visits, o => o.Ignore());

            // Visit
            CreateMap<Visit, VisitDto>()
                .ConstructUsing(v => new VisitDto(
                    v.Id, v.SubjectID, v.VisitPlanID,
                    v.VisitPlan != null ? v.VisitPlan.Name : string.Empty,
                    v.VisitPlan != null ? v.VisitPlan.WindowStartDay : 0,
                    v.VisitPlan != null ? v.VisitPlan.WindowEndDay : 0,
                    v.ScheduledDate, v.ActualDate,
                    v.Outcome.ToString(), v.Notes,
                    v.Status.ToString(),
                    v.CreatedAt, v.UpdatedAt));

            CreateMap<CreateVisitDto, Visit>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.VisitPlan, o => o.Ignore())
                .ForMember(d => d.DataLogs, o => o.Ignore())
                .ForMember(d => d.LabResults, o => o.Ignore())
                .ForMember(d => d.Deviations, o => o.Ignore())
                .ForMember(d => d.DataQueries, o => o.Ignore());

            CreateMap<UpdateVisitDto, Visit>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.SubjectID, o => o.Ignore())
                .ForMember(d => d.VisitPlanID, o => o.Ignore())
                .ForMember(d => d.ScheduledDate, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.VisitPlan, o => o.Ignore())
                .ForMember(d => d.DataLogs, o => o.Ignore())
                .ForMember(d => d.LabResults, o => o.Ignore())
                .ForMember(d => d.Deviations, o => o.Ignore())
                .ForMember(d => d.DataQueries, o => o.Ignore());

            // DataLog
            CreateMap<DataLog, DataLogDto>()
                .ConstructUsing(d => new DataLogDto(
                    d.Id, d.VisitID, d.FormName,
                    d.FieldsJSON, d.EnteredBy,
                    d.EnteredDate, d.Source.ToString(),
                    d.Status.ToString(),
                    d.CreatedAt, d.UpdatedAt));

            CreateMap<CreateDataLogDto, DataLog>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Visit, o => o.Ignore());

            CreateMap<UpdateDataLogDto, DataLog>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.VisitID, o => o.Ignore())
                .ForMember(d => d.FormName, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Visit, o => o.Ignore());
        }
    }
}
