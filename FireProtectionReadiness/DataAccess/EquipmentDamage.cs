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
    public class EquipmentDamage
    {
        public IEnumerable<FireEquipmentDamageReport> GetAllEquipmentDamageReport(string connectionString, string userName, int categoryId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                    var result = conn.Query<FireEquipmentDamageReport>("dbo.GetEquipmentDamageReport", param, commandType: CommandType.StoredProcedure).ToList();
                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public int DeleteEqDamage(int Id, string connectionString)
        {
            var id = Id;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();
                    var result = connection.Execute("dbo.DeleteFireEquipmentDamageReport", new { Id = id }, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;
                }
            }

            catch (Exception e)
            {
                return -2146232060;
            }

        }

        public int EditEquipmentDamageReportNewMobile([FromBody] FireEquipmentDamageReport equipmentDamage, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", equipmentDamage.Id);
                    param.Add("@flagStatus", equipmentDamage.FlagStatus);
                    param.Add("@title", equipmentDamage.Title);
                    param.Add("@date", equipmentDamage.Date);
                    param.Add("@reportBy", equipmentDamage.ReportBy);
                    param.Add("@remark", equipmentDamage.Remark);
                    param.Add("@fileName", equipmentDamage.FileName);
                    param.Add("@contentType", equipmentDamage.ContentType);
                    param.Add("@fileSize", equipmentDamage.FileSize);
                    param.Add("@data", equipmentDamage.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("UpdateFireEquipmentDamageReport", param, commandType: CommandType.StoredProcedure);

                    conn.Close();
                    return result;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int AddEquipmentDamageReportNewMobile([FromBody] FireEquipmentDamageReport equipmentDamage, string connectionString, string userName)
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@flagStatus", equipmentDamage.FlagStatus);
                    param.Add("@title", equipmentDamage.Title);
                    param.Add("@date", equipmentDamage.Date);
                    param.Add("@reportBy", equipmentDamage.ReportBy);
                    param.Add("@remark", equipmentDamage.Remark);
                    param.Add("@fileName", equipmentDamage.FileName);
                    param.Add("@contentType", equipmentDamage.ContentType);
                    param.Add("@fileSize", equipmentDamage.FileSize);
                    param.Add("@data", equipmentDamage.Data);
                    param.Add("@userName", userName);

                    var result = conn.Execute("AddFireEquipmentDamageReport", param, commandType: CommandType.StoredProcedure);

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

