using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Infrastructure
{
	public class RecruitmentDbContext : DbContext
	{

		public RecruitmentDbContext(DbContextOptions<RecruitmentDbContext> options)
			: base(options) { }

		public DbSet<Candidate> Candidates { get; set; } = null!;
		public DbSet<Campaign> Campaigns { get; set; } = null!;
		public DbSet<ContactAttempt> ContactAttempts { get; set; } = null!;
		public DbSet<PreScreen> PreScreens { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Column name mappings
			modelBuilder.Entity<Candidate>()
				.Property(c => c.Id)
				.HasColumnName("CandidateID");

			modelBuilder.Entity<Campaign>()
				.Property(c => c.Id)
				.HasColumnName("CampaignID");

			modelBuilder.Entity<ContactAttempt>()
				.Property(c => c.Id)
				.HasColumnName("AttemptID");

			modelBuilder.Entity<PreScreen>()
				.Property(p => p.Id)
				.HasColumnName("PreScreenID");

			// Enum → string conversions
			modelBuilder.Entity<Candidate>()
				.Property(c => c.Status)
				.HasConversion<string>();

			modelBuilder.Entity<Campaign>()
				.Property(c => c.Channel)
				.HasConversion<string>();

			modelBuilder.Entity<ContactAttempt>()
				.Property(c => c.Channel)
				.HasConversion<string>();

			modelBuilder.Entity<ContactAttempt>()
				.Property(c => c.Outcome)
				.HasConversion<string>();

			modelBuilder.Entity<PreScreen>()
				.Property(p => p.Result)
				.HasConversion<string>();

			// Relationships
			// Candidate (1) → ContactAttempt (*)
			modelBuilder.Entity<ContactAttempt>()
				.HasOne(ca => ca.Candidate)
				.WithMany(c => c.ContactAttempts)
				.HasForeignKey(ca => ca.CandidateID)
				.OnDelete(DeleteBehavior.Cascade);

			// Candidate (1) → PreScreen (*)
			modelBuilder.Entity<PreScreen>()
				.HasOne(ps => ps.Candidate)
				.WithMany(c => c.PreScreens)
				.HasForeignKey(ps => ps.CandidateID)
				.OnDelete(DeleteBehavior.Cascade);

			// Campaign (1) → Candidate (*)
			modelBuilder.Entity<Candidate>()
				.HasOne(c => c.Campaign)
				.WithMany(camp => camp.Candidates)
				.HasForeignKey(c => c.CampaignID)
				.OnDelete(DeleteBehavior.SetNull);

			// StudyID on Candidate and Campaign is a cross-context FK — no EF relationship configured
			// Referential integrity handled at application level

			// Indexes
			modelBuilder.Entity<Candidate>()
				.HasIndex(c => c.StudyID);

			modelBuilder.Entity<Campaign>()
				.HasIndex(c => c.StudyID);
		}

	}

}
