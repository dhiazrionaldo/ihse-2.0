using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEPart
    {
		public int Id { get; set; }
		public string PartName { get; set; }
		public int Weight { get; set; }
		public string TagNumber { get; set; }
		public string SCEName { get; set; }
		public bool IsCount { get; set; }
		public bool IsCritical { get; set; }
		public string ModifiedDate { get; set; }
		public string ModifiedBy { get; set; }
		public int TerminalId { get; set; }
	}
}
