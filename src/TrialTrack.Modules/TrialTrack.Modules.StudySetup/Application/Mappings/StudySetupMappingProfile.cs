using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TrialTrack.Modules.StudySetup.Application.Mappings
{
    public class StudySetupMappingProfile : Profile
    {
        public StudySetupMappingProfile()
        {
            // Study
            CreateMap<Study, StudyDto>()
                .ConstructUsing(s => new StudyDto(
                    s.Id, s.ProtocolNo, s.Title, s.Phase.ToString(),
                    s.Indication, s.StartDate, s.EndDate, s.Status,
                    s.CreatedAt, s.UpdatedAt));

            CreateMap<Study, StudyDetailDto>()
                .ConstructUsing((s, ctx) => new StudyDetailDto(
                    s.Id, s.ProtocolNo, s.Title, s.Phase.ToString(),
                    s.Indication, s.StartDate, s.EndDate, s.Status,
                    ctx.Mapper.Map<System.Collections.Generic.IEnumerable<StudyArmDto>>(s.StudyArms),
                    ctx.Mapper.Map<System.Collections.Generic.IEnumerable<SiteDto>>(s.Sites),
                    ctx.Mapper.Map<System.Collections.Generic.IEnumerable<EligibilityRuleDto>>(s.EligibilityRules),
                    s.CreatedAt, s.UpdatedAt));

            CreateMap<CreateStudyDto, Study>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.StudyArms, o => o.Ignore())
                .ForMember(d => d.Sites, o => o.Ignore())
                .ForMember(d => d.EligibilityRules, o => o.Ignore())
                .ForMember(d => d.ConsentVersions, o => o.Ignore())
                .ForMember(d => d.ConsentRecords, o => o.Ignore())
                .ForMember(d => d.Screenings, o => o.Ignore())
                .ForMember(d => d.Subjects, o => o.Ignore());

            CreateMap<UpdateStudyDto, Study>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ProtocolNo, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.StudyArms, o => o.Ignore())
                .ForMember(d => d.Sites, o => o.Ignore())
                .ForMember(d => d.EligibilityRules, o => o.Ignore())
                .ForMember(d => d.ConsentVersions, o => o.Ignore())
                .ForMember(d => d.ConsentRecords, o => o.Ignore())
                .ForMember(d => d.Screenings, o => o.Ignore())
                .ForMember(d => d.Subjects, o => o.Ignore());

            // StudyArm
            CreateMap<StudyArm, StudyArmDto>()
                .ConstructUsing(a => new StudyArmDto(
                    a.Id, a.StudyID, a.ArmName, a.AllocationRatio,
                    a.Status, a.CreatedAt, a.UpdatedAt));

            CreateMap<CreateStudyArmDto, StudyArm>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.RandomizationRefs, o => o.Ignore());

            CreateMap<UpdateStudyArmDto, StudyArm>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StudyID, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.RandomizationRefs, o => o.Ignore());

            // Site — PIName resolved at service layer
            CreateMap<Site, SiteDto>()
                .ConstructUsing(s => new SiteDto(
                    s.Id, s.StudyID, s.SiteCode, s.Name,
                    s.AddressJSON, s.PIUserID, string.Empty,
                    s.Status, s.CreatedAt, s.UpdatedAt));

            CreateMap<CreateSiteDto, Site>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.Screenings, o => o.Ignore())
                .ForMember(d => d.Subjects, o => o.Ignore());

            CreateMap<UpdateSiteDto, Site>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StudyID, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.Screenings, o => o.Ignore())
                .ForMember(d => d.Subjects, o => o.Ignore());

            // EligibilityRule
            CreateMap<EligibilityRule, EligibilityRuleDto>()
                .ConstructUsing(r => new EligibilityRuleDto(
                    r.Id, r.StudyID, r.RuleType.ToString(),
                    r.ExpressionJSON, r.Severity.ToString(),
                    r.Status, r.CreatedAt, r.UpdatedAt));

            CreateMap<CreateEligibilityRuleDto, EligibilityRule>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.CriterionChecks, o => o.Ignore());

            CreateMap<UpdateEligibilityRuleDto, EligibilityRule>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StudyID, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.Study, o => o.Ignore())
                .ForMember(d => d.CriterionChecks, o => o.Ignore());
        }
    }
}
