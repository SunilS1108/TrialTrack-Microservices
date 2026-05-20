using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Modules.StudySetup.Application.DTOs
{
	public class ConsentRecordDtos
	{
		public int ConsentID { get; set; }
		public int CandidateID { get; set; }
		public int StudyID { get; set; }
		public int ConsentVerID { get; set; }
		public string Method { get; set; } = string.Empty; 
		public DateTime SignedDate { get; set; }
		public string Signer { get; set; } = string.Empty; 
		public string DocumentURI { get; set; } = string.Empty; 
		public string Status { get; set; } = string.Empty; 

		
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}
