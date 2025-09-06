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
    public class SCEquipment
    {
        public object GetSCEEquipmentLatestAndList(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var result = conn.QueryMultiple("GetSCESummary", commandType: CommandType.StoredProcedure); //GetEquipmentSummary //Done
                var summary = result.ReadSingle<SCEDetail>();
                summary.SCEList = result.Read<SCEDetail>().ToList();
                conn.Close();
                return summary;
            }
        }

        public IEnumerable<SafetyCriticalEquipmentDetail> GetSCEList(string connectionString) //EquipmentDetail
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var result = conn.Query<SafetyCriticalEquipmentDetail>("GetSCEList", commandType: CommandType.StoredProcedure); //GetEquipmentList //Done

                conn.Close();
                return result;
            }
        }

        public IEnumerable<SCEListDropdown> GetSCEListByNameForDropdown(string equipmentName, string userName, string connectionString) //EquipmentListDropdown
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @SCEName = equipmentName, @userName = userName });
                var result = conn.Query<SCEListDropdown>("GetSCEListByNameForDropdown", param, commandType: CommandType.StoredProcedure); //GetEquipmentListByNameForDropdown //Done
                conn.Close();

                return result;
            }
        }
        public IEnumerable<SCEChart> GetSCEEquipmentChart(string connectionString, string userName) //EquipmentChart
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = conn.Query<SCEChart>("GetSCEDetailForChart", param, commandType: CommandType.StoredProcedure); //GetEquipmentDetailForChart //Done
                conn.Close();
                return result;
            }
        }

        public IEnumerable<SCEInspectionTable> GetSCEEquipmentByEquipmentListId(string connectionString, string SCEListId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @SCEListId = SCEListId });
                var result = conn.Query<SCEInspectionTable>("GetSCEListBySCEListId", param, commandType: CommandType.StoredProcedure); //GetEquipmentListByEquipmentListId //Done
                conn.Close();

                return result;
            }
        }

        public IEnumerable<SCESummaryChart> GetChartSCE(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { inspectionParts = "" });
                var result = conn.Query<SCESummaryChart>("GetSCESummaryChart", commandType: CommandType.StoredProcedure); //GetEquipmentSummaryChart //Done

                conn.Close();

                return result;

            }
        }

        public IEnumerable<SCESummaryChart> GetChartSCEMobile(string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = conn.Query<SCESummaryChart>("GetSCESummaryChartMobile", param, commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;

            }
        }

        public IEnumerable<SafetyCriticalEquipmentDetail> GetTotalInfoSCE(string connectionString, string userName, int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                var result = conn.Query<SafetyCriticalEquipmentDetail>("GetSCETotalInformation", param, commandType: CommandType.StoredProcedure); //GetEQTotalInformation //Done

                conn.Close();

                return result;
            }
        }

        public IEnumerable<SafetyCriticalEquipmentDetail> GetTotalInfoSCEMobile(string connectionString, string userName, int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                var result = conn.Query<SafetyCriticalEquipmentDetail>("GetSCETotalInformationMobile", param, commandType: CommandType.StoredProcedure); //GetEQTotalInformation //Done

                conn.Close();

                return result;
            }
        }

        public IEnumerable<SafetyCriticalEquipmentDetail> GetLatestInfoSCE(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { inspectionParts = "" });
                var result = conn.Query<SafetyCriticalEquipmentDetail>("GetSCELatestInformation", commandType: CommandType.StoredProcedure); //GetEQLatestInformation //Done

                conn.Close();

                return result;
            }
        }

        public int DeleteSCEInspectionScore(string connectionString, int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { SCEListId = id });
                param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                var result = conn.Execute("DeleteSCEInspectionScore", param, commandType: CommandType.StoredProcedure); //DeleteInspectionScore //Done
                var returnValue = param.Get<int>("returnValue");
                return returnValue;
            }
        }

        public IEnumerable<SCEDetailHistory> GetSCEEquipmentDetailHistory(string connectionString, string tagNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { tagNumber });
                var data = conn.Query<SCEDetailHistory>("GetSafetyCriticalEquipmentDetail", param, commandType: CommandType.StoredProcedure); //GetFireEquipmentDetail //Done
                conn.Close();

                return data;

            }
        }
        public IEnumerable<SCEPartHistory> GetSCEEquipmentPartHistory(string connectionString, int id, string tagNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @SCEDetailId = id, @tagNumber = tagNumber });
                var data = conn.Query<SCEPartHistory>("GetSCEPartBySCEDetailId", param, commandType: CommandType.StoredProcedure); //GetFireEquipmentPartByEquipmentDetailId //Done
                conn.Close();

                return data;
            }
        }

        public IEnumerable<SCEInspectionTable> GetSCEEquipmentPrintData(string connectionString, string SCECode)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @SCECode = SCECode });
                var result = conn.Query<SCEInspectionTable>("GetSCEHistoryPrintData", param, commandType: CommandType.StoredProcedure); //GetFireEquipmentHistoryPrintData //Done
                conn.Close();

                return result;
            }
        }

        public int SaveSCEInspectionParts(string connectionString, SafetyCriticalEquipmentDetail equipmentDetail, string username)
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts, username);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { inspectionSCEParts = inspectionParts });
                var result = conn.Execute("AddSCEInspectionScore", param, commandType: CommandType.StoredProcedure); //AddInspectionScore //Done

                conn.Close();

                return result;
            }
        }

        private DataTable CreatePartsData(IEnumerable<SCEInspectionTable> data, string userName)
        {
            using (DataTable dt = new DataTable())
            {
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("SCEListId", typeof(int));
                dt.Columns.Add("PartId", typeof(int));
                dt.Columns.Add("Score", typeof(int));
                dt.Columns.Add("TotalScore", typeof(int));
                dt.Columns.Add("Remark", typeof(string));
                dt.Columns.Add("ModifiedBy", typeof(string));

                foreach (var row in data)
                {
                    DataRow newDataRow = dt.NewRow();

                    newDataRow[0] = row.Id;
                    newDataRow[1] = row.SCElistId;
                    newDataRow[2] = row.PartId;
                    newDataRow[3] = row.Score;
                    newDataRow[4] = row.TotalScore;
                    newDataRow[5] = row.Remark;
                    newDataRow[6] = userName; //user login

                    dt.Rows.Add(newDataRow);
                }

                // TODO: pass dt
                return dt;
            }
        }
    }
}
