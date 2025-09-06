using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
	public class Location
	{
		public int Id { get; set; }
		public string LocationName { get; set; }
		public string LocationCode { get; set; }
		public string LocationType { get; set; }
		public string NewLocationName { get; set; }
		public string NewLocationCode { get; set; }
		public string NewLocationType { get; set; }
		public string NewTerminalId { get; set; }

		internal static void reload()
		{
			throw new NotImplementedException();
		}
	}
}
