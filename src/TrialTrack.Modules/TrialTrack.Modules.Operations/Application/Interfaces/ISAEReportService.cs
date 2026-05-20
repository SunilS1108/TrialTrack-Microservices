using System.Collections.Generic;
using System.Threading.Tasks;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Domain.Entities;

namespace TrialTrack.Modules.Operations.Application.Interfaces
{
    public interface ISAEReportService
    {
        Task<SAEReport> CreateAsync(SAEReportDTO.SAEReportCreateRequest request);
        Task<SAEReport?> GetByIdAsync(int id);
        Task<IEnumerable<SAEReport>> GetAllAsync();
        Task UpdateAsync(int id, SAEReportDTO.SAEReportUpdateRequest request);
        Task DeleteAsync(int id);
        Task<IEnumerable<SAEReportSubjectDto>> GetAllWithSubjectAsync();
        Task<IEnumerable<SAEReportStudySiteDto>>GetAllWithStudyAndSiteAsync(int aeId);
	}
}
