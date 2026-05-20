using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Operations.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Infrastructure
{
	public class OperationsDbContext : DbContext
	{
		public OperationsDbContext(DbContextOptions<OperationsDbContext> options)
			: base(options) { }

		public DbSet<VisitPlan> VisitPlans { get; set; } = null!;
		public DbSet<Visit> Visits { get; set; } = null!;
		public DbSet<DataLog> DataLogs { get; set; } = null!;
		public DbSet<ConMed> ConMeds { get; set; } = null!;
		public DbSet<LabResult> LabResults { get; set; } = null!;
		public DbSet<AdverseEvent> AdverseEvents { get; set; } = null!;
		public DbSet<SAEReport> SAEReports { get; set; } = null!;
		public DbSet<Deviation> Deviations { get; set; } = null!;
		public DbSet<DataQuery> DataQueries { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// ── Column name mappings ──────────────────────────────────────────
			modelBuilder.Entity<VisitPlan>().Property(v => v.Id).HasColumnName("VisitPlanID");
			modelBuilder.Entity<Visit>().Property(v => v.Id).HasColumnName("VisitID");
			modelBuilder.Entity<DataLog>().Property(d => d.Id).HasColumnName("DataLogID");
			modelBuilder.Entity<ConMed>().Property(c => c.Id).HasColumnName("ConMedID");
			modelBuilder.Entity<LabResult>().Property(l => l.Id).HasColumnName("LabResID");
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Id).HasColumnName("AEID");
			modelBuilder.Entity<SAEReport>().Property(s => s.Id).HasColumnName("SAEID");
			modelBuilder.Entity<Deviation>().Property(d => d.Id).HasColumnName("DeviationID");
			modelBuilder.Entity<DataQuery>().Property(q => q.Id).HasColumnName("QueryID");

			// ── Enum → string conversions ─────────────────────────────────────
			modelBuilder.Entity<VisitPlan>().Property(v => v.RequiredFlag).HasConversion<string>();
			modelBuilder.Entity<Visit>().Property(v => v.Outcome).HasConversion<string>();
			modelBuilder.Entity<Visit>().Property(v => v.Status).HasConversion<string>();
			modelBuilder.Entity<DataLog>().Property(d => d.Source).HasConversion<string>();
			modelBuilder.Entity<DataLog>().Property(d => d.Status).HasConversion<string>();
			modelBuilder.Entity<ConMed>().Property(c => c.Status).HasConversion<string>();
			modelBuilder.Entity<LabResult>().Property(l => l.Flag).HasConversion<string>();
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Severity).HasConversion<string>();
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Serious).HasConversion<string>();
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Causality).HasConversion<string>();
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Outcome).HasConversion<string>();
			modelBuilder.Entity<AdverseEvent>().Property(a => a.Status).HasConversion<string>();
			modelBuilder.Entity<SAEReport>().Property(s => s.Status).HasConversion<string>();
			modelBuilder.Entity<Deviation>().Property(d => d.Type).HasConversion<string>();
			modelBuilder.Entity<Deviation>().Property(d => d.Impact).HasConversion<string>();
			modelBuilder.Entity<Deviation>().Property(d => d.Status).HasConversion<string>();
			modelBuilder.Entity<DataQuery>().Property(q => q.Status).HasConversion<string>();

			// ── Relationships ─────────────────────────────────────────────────

			// VisitPlan (1) → Visit (*)
			modelBuilder.Entity<Visit>()
				.HasOne(v => v.VisitPlan)
				.WithMany(vp => vp.Visits)
				.HasForeignKey(v => v.VisitPlanID)
				.OnDelete(DeleteBehavior.Restrict);

			// Visit (1) → DataLog (*)
			modelBuilder.Entity<DataLog>()
				.HasOne(d => d.Visit)
				.WithMany(v => v.DataLogs)
				.HasForeignKey(d => d.VisitID)
				.OnDelete(DeleteBehavior.Cascade);

			// Visit (1) → LabResult (*)
			modelBuilder.Entity<LabResult>()
				.HasOne(l => l.Visit)
				.WithMany(v => v.LabResults)
				.HasForeignKey(l => l.VisitID)
				.OnDelete(DeleteBehavior.Restrict);

			// Visit (1) → Deviation (*)
			modelBuilder.Entity<Deviation>()
				.HasOne(d => d.Visit)
				.WithMany(v => v.Deviations)
				.HasForeignKey(d => d.VisitID)
				.OnDelete(DeleteBehavior.Restrict);

			// Visit (1) → DataQuery (*)
			modelBuilder.Entity<DataQuery>()
				.HasOne(q => q.Visit)
				.WithMany(v => v.DataQueries)
				.HasForeignKey(q => q.VisitID)
				.OnDelete(DeleteBehavior.Restrict);

			// AdverseEvent (1) ↔ SAEReport (1)
			modelBuilder.Entity<SAEReport>()
				.HasOne(s => s.AdverseEvent)
				.WithOne(a => a.SAEReport)
				.HasForeignKey<SAEReport>(s => s.AEID)
				.OnDelete(DeleteBehavior.Restrict);

			// Cross-context FKs (SubjectID, StudyID) — indexes only, no nav props
			modelBuilder.Entity<Visit>().HasIndex(v => v.SubjectID);
			modelBuilder.Entity<ConMed>().HasIndex(c => c.SubjectID);
			modelBuilder.Entity<LabResult>().HasIndex(l => l.SubjectID);
			modelBuilder.Entity<AdverseEvent>().HasIndex(a => a.SubjectID);
			modelBuilder.Entity<Deviation>().HasIndex(d => d.SubjectID);
			modelBuilder.Entity<DataQuery>().HasIndex(q => q.SubjectID);
			modelBuilder.Entity<VisitPlan>().HasIndex(vp => vp.StudyID);
		}
	}
}
