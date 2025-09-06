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
    public class IncidentReportNews
    {
        public IEnumerable<IncidentReportNew> GetAllIncidentReportNew(string connectionString, string userName, int categoryId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                    var result = conn.Query<IncidentReportNew>("dbo.GetIncidentReportNew", param, commandType: CommandType.StoredProcedure).ToList();
                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public int DeleteIncidentReportNew(int Id, string connectionString)
        {
            var id = Id;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();
                    var result = connection.Execute("dbo.DeleteIncidentReportNew", new { Id = id }, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;
                }
            }

            catch (Exception e)
            {
                return -2146232060;
            }

        }

        public int EditIncidentReportNewMobile([FromBody] IncidentReportNew incident, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", incident.Id);
                    param.Add("@flagStatus", incident.FlagStatus);
                    param.Add("@title", incident.Title);
                    param.Add("@date", incident.Date);
                    param.Add("@reportBy", incident.ReportBy);
                    param.Add("@description", incident.Description);
                    param.Add("@function", incident.Function);
                    param.Add("@section", incident.Section);
                    param.Add("@fileName", incident.FileName);
                    param.Add("@contentType", incident.ContentType);
                    param.Add("@fileSize", incident.FileSize);
                    param.Add("@data", incident.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("UpdateIncidentReportNew", param, commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int AddIncidentReportNewMobile([FromBody] IncidentReportNew incident, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@flagStatus", incident.FlagStatus);
                    param.Add("@title", incident.Title);
                    param.Add("@date", incident.Date);
                    param.Add("@reportBy", incident.ReportBy);
                    param.Add("@description", incident.Description);
                    param.Add("@function", incident.Function);
                    param.Add("@section", incident.Section);
                    param.Add("@fileName", incident.FileName);
                    param.Add("@contentType", incident.ContentType);
                    param.Add("@fileSize", incident.FileSize);
                    param.Add("@data", incident.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("AddIncidentReportNew", param, commandType: CommandType.StoredProcedure);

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

