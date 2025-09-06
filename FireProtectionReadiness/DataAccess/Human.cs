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
using Microsoft.AspNetCore.Mvc;

namespace FireProtectionReadiness.DataAccess
{
    public class Human
    {

        public IEnumerable<HumanReadiness> GetHumanReadiness(string connectionString)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.Query<HumanReadiness>("GetHumanReadiness", commandType: CommandType.StoredProcedure);

                    conn.Close();

                    return result;
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public object GetChartHumanReadiness(string connectionString)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.Query("GetChartDataHumanReadiness", commandType: CommandType.StoredProcedure);

                    conn.Close();

                    return result;
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public IEnumerable<HumanReadinessSummary> GetHumanReadinessesSummary(string connectionString)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.Query<HumanReadinessSummary>("GetHumanReadinessSummary", commandType: CommandType.StoredProcedure);

                    conn.Close();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

		public static int InsertHumanReadiness(string connectionString, HumanReadiness humanReadiness, string userName)
		{
			try
			{
				int result = 0;
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();

					DynamicParameters param = new DynamicParameters();
					param.Add("@nip", humanReadiness.NIP);
					param.Add("@name", humanReadiness.Name);
					param.Add("@position", humanReadiness.Position);
					param.Add("@phoneNumber", humanReadiness.PhoneNumber);
					param.Add("@userType", humanReadiness.UserType);
					param.Add("@userName", userName);

					result = conn.Execute("InsertHumanReadiness", param, commandType: CommandType.StoredProcedure);

					return result;
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static int DeleteHumanReadiness(string connectionString, int id)
        {
            try
            {
                int result = 0;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@nip", id);
                    result = conn.Execute("DeleteHumanReadiness", param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch( Exception ex)
            {
                throw ex;
            }


        }

        public int DeleteHuman (string connectionString, int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", id);
                    var result = conn.Execute("DeleteHumanReadiness", param, commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateHumanReadiness([FromBody] HumanReadiness human, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", human.Id);
                    param.Add("@nip", human.NIP);
                    param.Add("@name", human.Name);
                    param.Add("@position", human.Position);
                    param.Add("@phoneNumber", human.PhoneNumber);
                    param.Add("@isAvailable", human.IsAvailable);
                    param.Add("@remark", human.Remark);
                    param.Add("@userName", userName);

                    var result = conn.Execute("UpdateHumanReadiness", param, commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

    }
}
