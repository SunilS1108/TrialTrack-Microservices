//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;
//using TrialTrack.Modules.Identity.Domain.Entities;

//namespace TrialTrack.Modules.Identity.Infrastructure
//{
//	public class IdentityDbContext
//		: IdentityDbContext<AppUser, IdentityRole<int>, int>
//	{
//		public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
//			: base(options) { }

//		public DbSet<AuditLog> AuditLogs { get; set; } = null!;

//		// ✅ New table
//		public DbSet<UserStudySite> UserStudySites { get; set; } = null!;

//		protected override void OnModelCreating(ModelBuilder modelBuilder)
//		{
//			base.OnModelCreating(modelBuilder);

//			// AuditLog PK column name
//			modelBuilder.Entity<AuditLog>()
//				.Property(a => a.Id)
//				.HasColumnName("AuditID");

//			// UserStudySite PK column name
//			modelBuilder.Entity<UserStudySite>()
//				.Property(u => u.Id)
//				.HasColumnName("UserStudySiteID");

//			// Enum → string conversions
//			modelBuilder.Entity<AppUser>()
//				.Property(u => u.Role)
//				.HasConversion<string>();

//			modelBuilder.Entity<AppUser>()
//				.Property(u => u.Status)
//				.HasConversion<string>();

//			modelBuilder.Entity<UserStudySite>()
//				.Property(u => u.RoleInStudy)
//				.HasConversion<string>();

//			modelBuilder.Entity<UserStudySite>()
//				.Property(u => u.Status)
//				.HasConversion<string>();

//			// Unique email index
//			modelBuilder.Entity<AppUser>()
//				.HasIndex(u => u.Email)
//				.IsUnique();

//			// Relationship: AppUser (1) → AuditLog (*)
//			modelBuilder.Entity<AuditLog>()
//				.HasOne(a => a.AppUser)
//				.WithMany(u => u.AuditLogs)
//				.HasForeignKey(a => a.UserID)
//				.OnDelete(DeleteBehavior.Restrict);

//			// ✅ Relationship: AppUser (1) → UserStudySite (*)
//			modelBuilder.Entity<UserStudySite>()
//				.HasOne(u => u.AppUser)
//				.WithMany(a => a.UserStudySites)
//				.HasForeignKey(u => u.UserID)
//				.OnDelete(DeleteBehavior.Restrict);
//		}
//	}
//}


using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Infrastructure
{
	public class IdentityDbContext
		: IdentityDbContext<AppUser, IdentityRole<int>, int>
	{
		public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
			: base(options) { }

		public DbSet<AuditLog> AuditLogs { get; set; } = null!;
		public DbSet<UserStudySite> UserStudySites { get; set; } = null!;

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			//  AuditLog 
			// PK column name
			modelBuilder.Entity<AuditLog>()
				.Property(a => a.Id)
				.HasColumnName("AuditID");

			// Relationship: AppUser (1) → AuditLog (*)
			modelBuilder.Entity<AuditLog>()
				.HasOne(a => a.AppUser)
				.WithMany(u => u.AuditLogs)
				.HasForeignKey(a => a.UserID)
				.OnDelete(DeleteBehavior.Restrict);

			// AppUser 
			// Enum → string conversions
			modelBuilder.Entity<AppUser>()
				.Property(u => u.Role)
				.HasConversion<string>();

			modelBuilder.Entity<AppUser>()
				.Property(u => u.Status)
				.HasConversion<string>();

			// Unique email index
			modelBuilder.Entity<AppUser>()
				.HasIndex(u => u.Email)
				.IsUnique();

			//  UserStudySite 
			// PK column name
			modelBuilder.Entity<UserStudySite>()
				.Property(u => u.Id)
				.HasColumnName("UserStudySiteID");

			// Enum → string conversions
			modelBuilder.Entity<UserStudySite>()
				.Property(u => u.RoleInStudy)
				.HasConversion<string>();

			modelBuilder.Entity<UserStudySite>()
				.Property(u => u.Status)
				.HasConversion<string>();

			// Relationship: AppUser (1) → UserStudySite (*)
			modelBuilder.Entity<UserStudySite>()
				.HasOne(u => u.AppUser)
				.WithMany(a => a.UserStudySites)
				.HasForeignKey(u => u.UserID)
				.OnDelete(DeleteBehavior.Restrict);

			//  NEW — Unique index on UserID + StudyID + SiteID
			// Prevents same user being assigned to same study+site twice
			// Also makes HasAccessAsync query very fast
			modelBuilder.Entity<UserStudySite>()
				.HasIndex(u => new { u.UserID, u.StudyID, u.SiteID })
				.IsUnique();
		}
	}
}