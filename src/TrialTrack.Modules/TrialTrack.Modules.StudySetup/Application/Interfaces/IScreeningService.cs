using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts;
using TrialTrack.Modules.StudySetup.Application.DTOs;

namespace TrialTrack.Modules.StudySetup.Application.Interfaces
{
	public interface IScreeningService
	{
		Task<IEnumerable<ScreeningDto>> GetAllAsync();
		Task<IEnumerable<ScreeningDto>> GetByStudyIDAsync(int studyId);
		Task<IEnumerable<ScreeningDto>> GetBySiteIDAsync(int siteId);
		Task<IEnumerable<ScreeningDto>> GetByCandidateIDAsync(int candidateId);
		Task<ScreeningDto?> GetByIdAsync(int id);
		Task<ScreeningDto> CreateAsync(CreateScreeningDto dto);
		Task<ScreeningDto?> UpdateAsync(int id, UpdateScreeningDto dto);
		Task<bool> DeleteAsync(int id);

		Task<ScreeningWithStudySiteDto?>GetScreeningWithStudySiteAsync(int screeningId);

		Task<ScreeningWithCandidateResponseDto?>GetScreeningWithCandidateAsync(int screeningId);
		Task<IEnumerable<ScreeningListItemDto>>GetScreeningListByStudyAsync(int studyId);
	}
}
