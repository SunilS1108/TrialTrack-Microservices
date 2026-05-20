using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection.Emit;
using System.Text;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Infrastructure
{
	public class StudySetupDbContext : DbContext
	{
		public StudySetupDbContext(DbContextOptions<StudySetupDbContext> options)
			: base(options) { }

		public DbSet<Study> Studies { get; set; } = null!;
		public DbSet<StudyArm> StudyArms { get; set; } = null!;
		public DbSet<Site> Sites { get; set; } = null!;
		public DbSet<EligibilityRule> EligibilityRules { get; set; } = null!;
		public DbSet<Screening> Screenings { get; set; } = null!;
		public DbSet<CriterionCheck> CriterionChecks { get; set; } = null!;
		public DbSet<EligibilityDecision> EligibilityDecisions { get; set; } = null!;
		public DbSet<ConsentVersion> ConsentVersions { get; set; } = null!;
		public DbSet<ConsentRecord> ConsentRecords { get; set; } = null!;
		public DbSet<Subject> Subjects { get; set; } = null!;
		public DbSet<RandomizationRef> RandomizationRefs { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// ── Column name mappings ──────────────────────────────────────────
			modelBuilder.Entity<Study>().Property(s => s.Id).HasColumnName("StudyID");
			modelBuilder.Entity<StudyArm>().Property(sa => sa.Id).HasColumnName("ArmID");
			modelBuilder.Entity<Site>().Property(s => s.Id).HasColumnName("SiteID");
			modelBuilder.Entity<EligibilityRule>().Property(e => e.Id).HasColumnName("RuleID");
			modelBuilder.Entity<Screening>().Property(s => s.Id).HasColumnName("ScreeningID");
			modelBuilder.Entity<CriterionCheck>().Property(c => c.Id).HasColumnName("CheckID");
			modelBuilder.Entity<EligibilityDecision>().Property(e => e.Id).HasColumnName("DecisionID");
			modelBuilder.Entity<ConsentVersion>().Property(c => c.Id).HasColumnName("ConsentVerID");
			modelBuilder.Entity<ConsentRecord>().Property(c => c.Id).HasColumnName("ConsentID");
			modelBuilder.Entity<Subject>().Property(s => s.Id).HasColumnName("SubjectID");
			modelBuilder.Entity<RandomizationRef>().Property(r => r.Id).HasColumnName("RandID");

			// ── Enum → string conversions ─────────────────────────────────────
			modelBuilder.Entity<Study>().Property(s => s.Phase).HasConversion<string>();
			modelBuilder.Entity<EligibilityRule>().Property(e => e.RuleType).HasConversion<string>();
			modelBuilder.Entity<EligibilityRule>().Property(e => e.Severity).HasConversion<string>();
			modelBuilder.Entity<Screening>().Property(s => s.Status).HasConversion<string>();
			modelBuilder.Entity<CriterionCheck>().Property(c => c.Result).HasConversion<string>();
			modelBuilder.Entity<EligibilityDecision>().Property(e => e.Decision).HasConversion<string>();
			modelBuilder.Entity<ConsentRecord>().Property(c => c.Method).HasConversion<string>();
			modelBuilder.Entity<ConsentRecord>().Property(c => c.Signer).HasConversion<string>();
			modelBuilder.Entity<ConsentRecord>().Property(c => c.Status).HasConversion<string>();
			modelBuilder.Entity<Subject>().Property(s => s.Status).HasConversion<string>();
			modelBuilder.Entity<RandomizationRef>().Property(r => r.Method).HasConversion<string>();

			// ── Relationships ─────────────────────────────────────────────────

			// Study (1) → StudyArm (*)
			modelBuilder.Entity<StudyArm>()
				.HasOne(sa => sa.Study)
				.WithMany(s => s.StudyArms)
				.HasForeignKey(sa => sa.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Study (1) → Site (*)
			modelBuilder.Entity<Site>()
				.HasOne(s => s.Study)
				.WithMany(st => st.Sites)
				.HasForeignKey(s => s.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Study (1) → EligibilityRule (*)
			modelBuilder.Entity<EligibilityRule>()
				.HasOne(r => r.Study)
				.WithMany(s => s.EligibilityRules)
				.HasForeignKey(r => r.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Study (1) → Screening (*) — CandidateID is cross-context (no nav prop)
			modelBuilder.Entity<Screening>()
				.HasOne(s => s.Study)
				.WithMany(st => st.Screenings)
				.HasForeignKey(s => s.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Site (1) → Screening (*)
			modelBuilder.Entity<Screening>()
				.HasOne(s => s.Site)
				.WithMany(si => si.Screenings)
				.HasForeignKey(s => s.SiteID)
				.OnDelete(DeleteBehavior.Restrict);

			// Screening (1) → CriterionCheck (*)
			modelBuilder.Entity<CriterionCheck>()
				.HasOne(c => c.Screening)
				.WithMany(s => s.CriterionChecks)
				.HasForeignKey(c => c.ScreeningID)
				.OnDelete(DeleteBehavior.Cascade);

			// EligibilityRule (1) → CriterionCheck (*)
			modelBuilder.Entity<CriterionCheck>()
				.HasOne(c => c.EligibilityRule)
				.WithMany(r => r.CriterionChecks)
				.HasForeignKey(c => c.RuleID)
				.OnDelete(DeleteBehavior.Restrict);

			// Screening (1) ↔ EligibilityDecision (1)
			modelBuilder.Entity<EligibilityDecision>()
				.HasOne(e => e.Screening)
				.WithOne(s => s.EligibilityDecision)
				.HasForeignKey<EligibilityDecision>(e => e.ScreeningID)
				.OnDelete(DeleteBehavior.Cascade);

			// Study (1) → ConsentVersion (*)
			modelBuilder.Entity<ConsentVersion>()
				.HasOne(cv => cv.Study)
				.WithMany(s => s.ConsentVersions)
				.HasForeignKey(cv => cv.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Study (1) → ConsentRecord (*) — CandidateID is cross-context
			modelBuilder.Entity<ConsentRecord>()
				.HasOne(cr => cr.Study)
				.WithMany(s => s.ConsentRecords)
				.HasForeignKey(cr => cr.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// ConsentVersion (1) → ConsentRecord (*)
			modelBuilder.Entity<ConsentRecord>()
				.HasOne(cr => cr.ConsentVersion)
				.WithMany(cv => cv.ConsentRecords)
				.HasForeignKey(cr => cr.ConsentVerID)
				.OnDelete(DeleteBehavior.Restrict);

			// Study (1) → Subject (*)
			modelBuilder.Entity<Subject>()
				.HasOne(s => s.Study)
				.WithMany(st => st.Subjects)
				.HasForeignKey(s => s.StudyID)
				.OnDelete(DeleteBehavior.Restrict);

			// Site (1) → Subject (*)
			modelBuilder.Entity<Subject>()
				.HasOne(s => s.Site)
				.WithMany(si => si.Subjects)
				.HasForeignKey(s => s.SiteID)
				.OnDelete(DeleteBehavior.Restrict);

			// Subject (1) ↔ RandomizationRef (1)
			modelBuilder.Entity<RandomizationRef>()
				.HasOne(r => r.Subject)
				.WithOne(s => s.RandomizationRef)
				.HasForeignKey<RandomizationRef>(r => r.SubjectID)
				.OnDelete(DeleteBehavior.Cascade);

			// StudyArm (1) → RandomizationRef (*)
			modelBuilder.Entity<RandomizationRef>()
				.HasOne(r => r.StudyArm)
				.WithMany(sa => sa.RandomizationRefs)
				.HasForeignKey(r => r.ArmID)
				.OnDelete(DeleteBehavior.Restrict);

			// ── Indexes ───────────────────────────────────────────────────────
			modelBuilder.Entity<Study>()
				.HasIndex(s => s.ProtocolNo)
				.IsUnique();

			modelBuilder.Entity<Site>()
				.HasIndex(s => s.SiteCode)
				.IsUnique();

			modelBuilder.Entity<Subject>()
				.HasIndex(s => s.SubjectCode)
				.IsUnique();

			modelBuilder.Entity<Screening>()
				.HasIndex(s => new { s.CandidateID, s.StudyID });

			// Cross-context FK indexes (no nav props, still worth indexing)
			modelBuilder.Entity<Screening>().HasIndex(s => s.CandidateID);
			modelBuilder.Entity<ConsentRecord>().HasIndex(c => c.CandidateID);
			modelBuilder.Entity<Subject>().HasIndex(s => s.CandidateID);
		}
	}

}
