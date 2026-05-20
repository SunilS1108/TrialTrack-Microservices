using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Identity.Domain.Entities;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Infrastructure
{
	public class MonitoringDbContext : DbContext
	{

		public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options)
			: base(options) { }

		public DbSet<PROSchedule> PROSchedules { get; set; } = null!;
		public DbSet<PROEntryRef> PROEntryRefs { get; set; } = null!;
		public DbSet<DeviceDataRef> DeviceDataRefs { get; set; } = null!;
		public DbSet<TrialReport> TrialReports { get; set; } = null!;
		public DbSet<Notification> Notifications { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// ── Column name mappings ──────────────────────────────────────────
			modelBuilder.Entity<PROSchedule>().Property(p => p.Id).HasColumnName("ProSchedID");
			modelBuilder.Entity<PROEntryRef>().Property(p => p.Id).HasColumnName("ProEntryID");
			modelBuilder.Entity<DeviceDataRef>().Property(d => d.Id).HasColumnName("DeviceRefID");
			modelBuilder.Entity<TrialReport>().Property(t => t.Id).HasColumnName("ReportID");
			modelBuilder.Entity<Notification>().Property(n => n.Id).HasColumnName("NotificationID");

			// ── Enum → string conversions ─────────────────────────────────────
			modelBuilder.Entity<PROSchedule>().Property(p => p.Frequency).HasConversion<string>();
			modelBuilder.Entity<PROSchedule>().Property(p => p.Status).HasConversion<string>();
			modelBuilder.Entity<PROEntryRef>().Property(p => p.Status).HasConversion<string>();
			modelBuilder.Entity<DeviceDataRef>().Property(d => d.DeviceType).HasConversion<string>();
			modelBuilder.Entity<DeviceDataRef>().Property(d => d.Status).HasConversion<string>();
			modelBuilder.Entity<Notification>().Property(n => n.Category).HasConversion<string>();
			modelBuilder.Entity<Notification>().Property(n => n.Status).HasConversion<string>();

			// ── Relationships ─────────────────────────────────────────────────

			// PROSchedule (1) → PROEntryRef (*)
			modelBuilder.Entity<PROEntryRef>()
				.HasOne(p => p.PROSchedule)
				.WithMany(ps => ps.PROEntryRefs)
				.HasForeignKey(p => p.ProSchedID)
				.OnDelete(DeleteBehavior.Cascade);

			// Cross-context FK indexes (SubjectID, UserID — no nav props)
			modelBuilder.Entity<PROSchedule>().HasIndex(p => p.SubjectID);
			modelBuilder.Entity<DeviceDataRef>().HasIndex(d => d.SubjectID);
			modelBuilder.Entity<Notification>().HasIndex(n => n.UserID);
			modelBuilder.Entity<Notification>().HasIndex(n => n.SubjectID);
		}


	}

}
