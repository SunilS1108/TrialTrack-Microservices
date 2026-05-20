using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TrialTrack.SharedKernel;

namespace TrialTrack.Modules.StudySetup.Domain.Entities
{
	public class Site : BaseEntity
	{
		[Required]
		public int StudyID { get; set; }

		[Required]
		[MaxLength(50)]
		public string SiteCode { get; set; } = string.Empty;

		[Required]
		[MaxLength(150)]
		public string Name { get; set; } = string.Empty;

		public string AddressJSON { get; set; } = string.Empty;

		/// <summary>Cross-context FK to Identity.User (PIUserID). No nav property.</summary>
		[Required]
		public int PIUserID { get; set; }

		[Required]
		[MaxLength(50)]
		public string Status { get; set; } = string.Empty;

		// Navigation properties
		[ForeignKey(nameof(StudyID))]
		public virtual Study Study { get; set; } = null!;

		public virtual ICollection<Screening> Screenings { get; set; } = new List<Screening>();
		public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
	}


}

