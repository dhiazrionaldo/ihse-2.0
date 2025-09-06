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
    public class FireProcedure
    {

        public object GetFireProcedureIfrs(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var result = conn.Query<Object>("GetFireProcedureIFRS", commandType: CommandType.StoredProcedure);
                conn.Close();
                return result;
            }
        }

        public object GetFireProcedure(string connectionString)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.QueryMultiple("GetFireProcedure", commandType: CommandType.StoredProcedure);
                    var dataSummary = result.Read<Object>();
                    var dataList = result.Read<Models.FireProcedure>();

                    conn.Close();
                    return Tuple.Create(dataSummary, dataList);

                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public object GetFireProcedureSummary(string connectionString)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.Query("GetFireProcedureSummary", commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;

                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public IEnumerable<FireProcedureCategory> GetCategoryFireProcedure(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                var result = conn.Query<FireProcedureCategory>("GetCategoryProcedure", commandType: CommandType.StoredProcedure);
                conn.Close();
                return result;

            }

        }

        public IEnumerable<FireProcedureCategory> GetCategoryTraining(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                var result = conn.Query<FireProcedureCategory>("GetCategoryTraining", commandType: CommandType.StoredProcedure);
                conn.Close();
                return result;
            }
        }

        public int DeleteProcedure(string connectionString, int Id)
        {
            var id = Id;
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var result = connection.Execute("dbo.DeleteProcedureReadiness", new { Id = id }, commandType: CommandType.StoredProcedure);

                connection.Close();
                return result;
            }
        }
    }
}
