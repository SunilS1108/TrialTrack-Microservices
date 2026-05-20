using System;
using System.Collections.Generic;
using System.Text;

namespace TrialTrack.Contracts.Subjects
{
    public class SubjectPublicDto
    {
        public int Id { get; set; }          // BaseEntity PK serialized as "id"
        public int SubjectID { get; set; }   // kept for backward compat; may be 0
        public int StudyID { get; set; }
        public int SiteID { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty; // "Enrolled"/"Active"/"Completed"/"Withdrawn"/"ScreenFail"
    }
}
