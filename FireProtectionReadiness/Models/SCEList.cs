using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
    public class SCEList
    {
		public int Id { get; set; }
		public string TagNumber { get; set; }
		public string SCEName { get; set; }
		public int LocationId { get; set; }
		public string LocationName { get; set; }
		public string SubLocation { get; set; }
		public string SCENumber { get; set; }
		public int SCEDetailId { get; set; }
		public string SCECode { get; set; }
		public bool isUnique { get; set; }
		public string ModifiedDate { get; set; }
		public string ModifiedBy { get; set; }
		public int TerminalId { get; set; }
	}
}
