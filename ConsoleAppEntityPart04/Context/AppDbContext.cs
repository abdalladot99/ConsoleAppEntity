using ConsoleAppEntityPart04.Configuration_Classes;
using ConsoleAppEntityPart04.Model;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppEntityPart04.Context
{
	public class AppDbContext:DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Project> Projects { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			base.OnConfiguring(optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MyDbaa;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False"));
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			 
			modelBuilder.ApplyConfiguration(new ProjectConfigurations());

		}
	}
}
