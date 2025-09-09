using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppEntityPart04.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleAppEntityPart04.Configuration_Classes
{
	internal class ProjectConfigurations : IEntityTypeConfiguration<Project>
	{
		public void Configure(EntityTypeBuilder<Project> entity)
		{
 			entity.HasKey(p => p.Id);
			entity.Property(p => p.Id)
				  .UseIdentityColumn(seed: 10, increment: 10);

			// 2- Name => varchar(50), default "OurProject", Required
			entity.Property(p => p.Name)
				  .HasColumnType("varchar(50)")
				  .HasDefaultValue("OurProject")
				  .IsRequired();

			// 3- Cost => money datatype + Range constraint
			entity.Property(p => p.Cost)
				  .HasColumnType("money");

			entity.HasCheckConstraint("CK_Project_Cost", "Cost BETWEEN 500000 AND 3500000");
		}

	}
}
