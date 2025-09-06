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
    public class UnsafeActConditions
	{
        public IEnumerable<UnsafeActCondition> GetAllUnsafeActCondition(string connectionString, string userName, int categoryId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                    var result = conn.Query<UnsafeActCondition>("dbo.GetAllUnsafeActCondition", param, commandType: CommandType.StoredProcedure).ToList();
                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public int DeleteUnsafeActCondition(int Id, string connectionString)
        {
            var id = Id;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();
                    var result = connection.Execute("dbo.DeleteUnsafeActCondition", new { Id = id }, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;
                }
            }

            catch (Exception e)
            {
                return -2146232060;
            }

        }

        public int EditUnsafeActConditionReportNewMobile([FromBody] UnsafeActCondition unsafeActCondition, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", unsafeActCondition.Id);
                    param.Add("@flagStatus", unsafeActCondition.FlagStatus);
                    param.Add("@title", unsafeActCondition.Title);
                    param.Add("@date", unsafeActCondition.Date);
                    param.Add("@reportBy", unsafeActCondition.ReportBy);
                    param.Add("@description", unsafeActCondition.Description);
                    param.Add("@function", unsafeActCondition.Function);
                    param.Add("@section", unsafeActCondition.Section);
                    param.Add("@fileName", unsafeActCondition.FileName);
                    param.Add("@contentType", unsafeActCondition.ContentType);
                    param.Add("@fileSize", unsafeActCondition.FileSize);
                    param.Add("@data", unsafeActCondition.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("UpdateUnsafeActCondition", param, commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int AddUnsafeActConditionReportNewMobile([FromBody] UnsafeActCondition unsafeActCondition, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@flagStatus", unsafeActCondition.FlagStatus);
                    param.Add("@title", unsafeActCondition.Title);
                    param.Add("@date", unsafeActCondition.Date);
                    param.Add("@reportBy", unsafeActCondition.ReportBy);
                    param.Add("@description", unsafeActCondition.Description);
                    param.Add("@function", unsafeActCondition.Function);
                    param.Add("@section", unsafeActCondition.Section);
                    param.Add("@fileName", unsafeActCondition.FileName);
                    param.Add("@contentType", unsafeActCondition.ContentType);
                    param.Add("@fileSize", unsafeActCondition.FileSize);
                    param.Add("@data", unsafeActCondition.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("AddUnsafeActCondition", param, commandType: CommandType.StoredProcedure);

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

