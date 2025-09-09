using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppEntityPart04.Model
{
	public class Project
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public decimal Cost { get; set; }
	}
}
