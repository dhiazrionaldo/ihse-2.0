using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FireProtectionReadiness.Models
{
	public class ResultSet<T> where T : new()
	{
		List<T> rows;
		public ResultSet()
		{
			rows = new List<T>();
		}
		public IEnumerable<T> Rows
		{
			get { return this.rows; }
			set { this.rows.AddRange(value); }
		}
		
		public int ReturnValue { get; set; }

	}
}
