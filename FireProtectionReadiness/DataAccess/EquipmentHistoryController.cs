using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using FireProtectionReadiness.Models;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace FireProtectionReadiness.DataAccess
{
    public class EquipmentHistoryController
    {
		public object EquipmentHistory(string connectionString, string tagNumber)
		{
			try
			{
				int result = 0;
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();

					DynamicParameters param = new DynamicParameters(new { tagNumber = tagNumber });
					param.Add("@tagNumber", tagNumber);
					
					result = conn.Execute("GetFireEquipmentDetail", param, commandType: CommandType.StoredProcedure);

					return result;
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}