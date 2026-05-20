using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure;
using TrialTrack.SharedKernel.Enums;
using static TrialTrack.SharedKernel.Enums.Enum;
// Removed 'using static TrialTrack.SharedKernel.Enums.Enum;' to avoid conflicts

namespace TrialTrack.Modules.Operations.Infrastructure.Seeding
{
	internal class MedicineSeeder
	{
		public static void Seed(OperationsDbContext context)
		{
			// Seed ConMeds
			if (!context.ConMeds.Any())
			{
				var drugs = new[] { "Aspirin", "Lisinopril", "Paracetamol", "Metformin", "Atorvastatin" };

				// Explicitly use System.Enum to resolve the red error
				var conMedStatuses = System.Enum.GetValues(typeof(ConMedStatus)).Cast<ConMedStatus>().ToArray();

				var conMeds = Enumerable.Range(1, 20).Select(i => new ConMed
				{
					SubjectID = (i % 60) + 1,
					DrugName = drugs[i % drugs.Length],
					Dose = 50 + (i * 5),
					Unit = "mg",
					Frequency = i % 2 == 0 ? "Once Daily" : "Twice Daily",
					Route = "Oral",
					Indication = i % 2 == 0 ? "Hypertension" : "Diabetes",
					StartDate = DateTime.UtcNow.AddMonths(-i),
					EndDate = i % 3 == 0 ? DateTime.UtcNow.AddMonths(-(i - 1)) : null,
					Status = conMedStatuses[i % conMedStatuses.Length]
				}).ToList();

				context.ConMeds.AddRange(conMeds);
				context.SaveChanges();
			}

			// Seed LabResults
			if (!context.LabResults.Any())
			{
				var analytes = new[] { "Hemoglobin", "Serum Creatinine", "Platelet Count", "Potassium", "Glucose" };
				var flags = System.Enum.GetValues(typeof(LabFlag)).Cast<LabFlag>().ToArray();

				var labResults = Enumerable.Range(1, 20).Select(i => new LabResult
				{
					SubjectID = (i % 60) + 1,
					VisitID = ((i - 1) % 96) + 1,
					Analyte = analytes[i % analytes.Length],
					Value = 10 + (i % 10) * 1.5,
					Unit = i % 2 == 0 ? "mg/dL" : "g/dL",
					RefRangeJSON = "{\"min\": 10, \"max\": 20}",
					Flag = flags[i % flags.Length],
					CollectedDate = DateTime.UtcNow.AddDays(-i),
					ReportedDate = DateTime.UtcNow.AddDays(-(i - 1)),
					SourceURI = $"https://lab-storage.trialtrack.com/reports/res_{i:D3}.pdf"
				}).ToList();

				context.LabResults.AddRange(labResults);
				context.SaveChanges();
			}

			// Seed AdverseEvents
			if (!context.AdverseEvents.Any())
			{
				var severities = System.Enum.GetValues(typeof(AESeverity)).Cast<AESeverity>().ToArray();
				var causalities = System.Enum.GetValues(typeof(AECausality)).Cast<AECausality>().ToArray();
				var outcomes = System.Enum.GetValues(typeof(AEOutcome)).Cast<AEOutcome>().ToArray();
				var aeStatuses = System.Enum.GetValues(typeof(AEStatus)).Cast<AEStatus>().ToArray();

				var adverseEvents = Enumerable.Range(1, 20).Select(i => new AdverseEvent
				{
					SubjectID = (i % 60) + 1,
					OnsetDate = DateTime.UtcNow.AddDays(-i),
					EventTerm = $"Event {i}",
					Severity = severities[i % severities.Length],
					Serious = i % 2 == 0 ? EventYesNo.Yes : EventYesNo.No,
					Causality = causalities[i % causalities.Length],
					Outcome = outcomes[i % outcomes.Length],
					Narrative = $"Narrative for AE {i}",
					Status = aeStatuses[i % aeStatuses.Length]
				}).ToList();

				context.AdverseEvents.AddRange(adverseEvents);
				context.SaveChanges();
			}

			// Seed SAEReports
			if (!context.SAEReports.Any())
			{
				var saeStatuses = System.Enum.GetValues(typeof(SAEStatus)).Cast<SAEStatus>().ToArray();

				var saeReports = Enumerable.Range(1, 20).Select(i => new SAEReport
				{
					AEID = (i % 20) + 1,
					ReportedDate = DateTime.UtcNow.AddDays(-i),
					RegulatoryRef = $"REG-{2026 + i}-{i:D3}",
					ActionsTaken = $"Actions taken for SAE {i}",
					ReporterUserID = (i % 5) + 1,
					Status = saeStatuses[i % saeStatuses.Length]
				}).ToList();

				context.SAEReports.AddRange(saeReports);
				context.SaveChanges();
			}
		}
	}
}