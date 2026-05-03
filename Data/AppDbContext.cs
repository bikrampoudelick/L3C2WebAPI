using L3C2WebAPI.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace L3C2WebAPI.Data
{
	public class AppDbContext : IdentityDbContext<IdentityUser<long>,IdentityRole<long>,long>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{

		}

		public DbSet<Course> Courses { get; set; }
		public DbSet<Module> Modules { get; set; }
		public DbSet<Student> Students { get; set; }
		public DbSet<Enrollment> Enrollments { get; set; }


		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<IdentityUser<long>>().ToTable("Users");
			builder.Entity<IdentityRole<long>>().ToTable("Roles");
			builder.Entity<IdentityUserRole<long>>().ToTable("UserRoles");

			SeedRoles(builder);


		}

		public  void SeedRoles(ModelBuilder builder)
		{
			List<IdentityRole<long>> roles = [

				new IdentityRole<long> {
					Id = 1,
					Name = "Admin",
					NormalizedName = "ADMIN",
					ConcurrencyStamp = Guid.NewGuid().ToString()
				},
				new IdentityRole<long> {
					Id = 2,
					Name = "Instructor",
					NormalizedName = "INSTRUCTOR",
					ConcurrencyStamp = Guid.NewGuid().ToString()
				},
				new IdentityRole<long> {
					Id = 3,
					Name = "Student",
					NormalizedName = "STUDENT",
					ConcurrencyStamp = Guid.NewGuid().ToString()
				}
				];

			builder.Entity<IdentityRole<long>>().HasData(roles);
		}
	}
}
