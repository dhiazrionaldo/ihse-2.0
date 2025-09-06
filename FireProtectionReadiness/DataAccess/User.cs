using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using FireProtectionReadiness.Models;
using Dapper;
using System.Data.SqlClient;
using System.Data;

namespace FireProtectionReadiness.DataAccess
{
	public class User
	{
		public IEnumerable<Models.User> GetUser(int pageIndex, int pageSize, string q, int rowCounts, string connectionString)
		{
			

			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, pageIndex = 0, pageSize = 10, rowCount = 0 });
					var result = connection.Query<Models.User>("GetUser", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch(Exception e)
				{
					return null;
				}

			}

		}
	}
}



