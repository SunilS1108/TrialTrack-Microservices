using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TrialTrack.SharedKernel.Enums
{
	public class Enum
	{

		[JsonConverter(typeof(JsonStringEnumConverter))]
		public enum UserStatus
		{
			Active,
			Inactive,
			Locked
		}

		//New Enum added for site related scopes
		public enum UserStudySiteStatus
		{
			Active,
			Inactive
		}

		[JsonConverter(typeof(JsonStringEnumConverter))]
		public enum UserRole
		{
			Recruiter,
			SiteCoordinator,
			Nurse,
			Investigator,
			CRA,
			DataManager,
			Sponsor,
			Admin
		}
		public enum DeviceDataStatus { Received, Missing, Invalid }
		public enum DeviceTypeEnum { Fitbit, Others }
		public enum NotificationCategory { Visit, Consent, AE, Query, Recruitment }
		public enum NotificationStatus { Unread, Read, Dismissed }
		public enum ProEntryStatus { Received, Missing, Invalid }
		public enum ProFrequency { Daily, Weekly, AtVisit }
		public enum ProScheduleStatus { Received, Missing, Invalid }
		public enum AESeverity { Mild, Moderate, Severe }
		public enum AECausality { Unrelated, Possible, Probable, Definite }
		public enum AEOutcome { Recovering, Recovered, Ongoing, Fatal }
		public enum AEStatus { Open, FollowUp, Closed }
		public enum EventYesNo { No, Yes }
		public enum ConMedStatus { Active, Stopped }
		public enum LogSource { SDC, eCRFRef }
		public enum LogStatus { Draft, Complete, Locked }
		public enum QueryStatus { Open, Answered, Closed }
		public enum DeviationType { Major, Minor }
		public enum DeviationImpact { Safety, Efficacy, Administrative }
		public enum DeviationStatus { Open, UnderReview, Resolved }
		public enum LabFlag { Low, Normal, High, Critical }
		public enum SAEStatus { Draft, Submitted, Closed }
		public enum VisitOutcome { Completed, Partial, Missed, Rescheduled }
		public enum VisitStatus { Open, Locked }
		public enum YesNo { Yes, No }
		public enum CampaignChannel { Call, SMS, Email, Ad, Clinic }
		public enum CandidateStatus { New, PreScreen, Screening, Enrolled, ScreenFail, Withdrawn }
		public enum OutreachOutcome { Connected, LeftMsg, NoAnswer, Declined }
		public enum ContactChannel { Call, Email, Sms, InPerson }
		public enum PreScreenResult { Eligible, Review, NotEligible }
		public enum ConsentMethod { Paper, eConsentRef }
		public enum SignerRole { Participant, LegallyAuthorizedRepresentative }
		public enum ConsentStatus { Valid, Withdrawn, Expired }
		public enum CheckResult { Pass, Fail, NA }
		public enum EligibilityStatus { Eligible, NotEligible }
		public enum RuleType { Inclusion, Exclusion }
		public enum RuleSeverity { Hard, Soft }
		public enum RandomizationMethod { Block, Stratified, Other }
		public enum ScreeningStatus { Ongoing, Eligible, ScreenFail }
		public enum StudyPhase { I, II, III, IV }
		public enum SubjectStatus { Enrolled, Active, Completed, Withdrawn, ScreenFail }
    }
}
