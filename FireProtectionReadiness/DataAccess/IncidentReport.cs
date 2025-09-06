using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using FireProtectionReadiness.Models;
using Dapper;
using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;


namespace FireProtectionReadiness.DataAccess
{
    public class IncidentReport
    {
        public IEnumerable<Models.IncidentReport> GetAllIncident(string connectionString, string userName)
        {
            try
            {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        DynamicParameters param = new DynamicParameters(new { userName = userName});
                        var result = connection.Query<Models.IncidentReport>("dbo.GetAllIncidentReport", param, commandType: CommandType.StoredProcedure).ToList();

                        connection.Close();

                        return result;
                    }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public IEnumerable <Models.IncidentReport> GetIncident(int q, string connectionString)
        {
            var Id = q;
            try
            {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        //DynamicParameters param = new DynamicParameters(new { keyword = q });
                        var result = connection.Query<Models.IncidentReport>("dbo.GetIncidentReport", new { q = Id }, commandType: CommandType.StoredProcedure);

                        connection.Close();

                    return result;
                    }
            }
            catch (Exception e)
            {
                return null;
            }

        }
        public int DeleteIncident (int Id, string connectionString)
        {
            var id = Id;
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    var result = connection.Execute("dbo.DeleteIncidentReport", new { Id = id }, commandType: CommandType.StoredProcedure);

                    connection.Close();

                    return result;
                }
            }
            catch (Exception e)
            {
                return -2146232060;
            }
        }


    }
}
