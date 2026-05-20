using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
    public record SiteDto(
        [property: JsonPropertyName("id")] int SiteID,
        int StudyID,
        string SiteCode,
        string Name,
        string AddressJSON,
        int PIUserID,
        string PIName,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record CreateSiteDto(
        [Required] int StudyID,
        [Required][MaxLength(50)] string SiteCode,
        [Required][MaxLength(150)] string Name,
        string AddressJSON,
        [Required] int PIUserID,
        [Required][MaxLength(50)] string Status
    );

    public record UpdateSiteDto(
        [Required][MaxLength(50)] string SiteCode,
        [Required][MaxLength(150)] string Name,
        string AddressJSON,
        [Required] int PIUserID,
        [Required][MaxLength(50)] string Status
    );
}