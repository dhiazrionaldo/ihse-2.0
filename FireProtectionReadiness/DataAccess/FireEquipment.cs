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
    public class FireEquipment
    {
        public object GetFireEquipmentLatestAndList(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var result = conn.QueryMultiple("GetEquipmentSummary", commandType: CommandType.StoredProcedure);
                var summary = result.ReadSingle<EQDetail>();
                summary.EQList = result.Read<EQDetail>().ToList();
                conn.Close();
                return summary;
            }
        }

        public IEnumerable<EquipmentDetail> GetEquipmentList(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var result = conn.Query<EquipmentDetail>("GetEquipmentList", commandType: CommandType.StoredProcedure);

                conn.Close();
                return result;
            }
        }

        public IEnumerable<EquipmentListDropdown> GetEquipmentListByNameForDropdown(string equipmentName, string userName, string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { equipmentName = equipmentName, userName= userName });
                var result = conn.Query<EquipmentListDropdown>("GetEquipmentListByNameForDropdown", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return result;
            }
        }

        public IEnumerable<EquipmentListNotReady> GetNotReadyEquipmentListByName(string equipmentName, string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { equipmentName = equipmentName });
                var result = conn.Query<EquipmentListNotReady>("GetEquipmentNotReadyEquipmentList", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return result;
            }
        }

        public IEnumerable<EquipmentChart> GetFireEquipmentChart(string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = conn.Query<EquipmentChart>("GetEquipmentDetailForChart", param, commandType: CommandType.StoredProcedure);
                conn.Close();
                return result;
            }
        }

        public IEnumerable<InspectionEquipmentTable> GetFireEquipmentByEquipmentListId(string connectionString, string equipmentListId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { equipmentListId = equipmentListId });
                var result = conn.Query<InspectionEquipmentTable>("GetEquipmentListByEquipmentListId", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return result;
            }
        }

        public IEnumerable<EquipmentSummaryChart> GetChartEquipment(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { inspectionParts = "" });
                var result = conn.Query<EquipmentSummaryChart>("GetEquipmentSummaryChart", commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;

            }
        }

        public IEnumerable<EquipmentSummaryChart> GetChartEquipmentMobile(string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = conn.Query<EquipmentSummaryChart>("GetEquipmentSummaryChartMobile", param, commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;

            }
        }

        public IEnumerable<EquipmentDetail> GetTotalInfoEquipment(string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = conn.Query<EquipmentDetail>("GetEQTotalInformation", param, commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;
            }
        }

        public IEnumerable<EquipmentDetail> GetTotalInfoEquipmentValidation(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { inspectionParts = "" });
                var result = conn.Query<EquipmentDetail>("GetEQTotalInformationValidation", commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;
            }
        }

		public IEnumerable<EquipmentDetail> GetTotalInfoEquipmentFilter(int categoryId, string connectionString)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				//var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

				conn.Open();
				DynamicParameters param = new DynamicParameters(new { categoryId = categoryId });
				var result = conn.Query<EquipmentDetail>("GetEQTotalInformationfilter", param, commandType: CommandType.StoredProcedure);

				conn.Close();

				return result;
			}
		}

		public IEnumerable<EquipmentDetail> GetLatestInfoEquipment(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts);

                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { inspectionParts = "" });
                var result = conn.Query<EquipmentDetail>("GetEQLatestInformation", commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;
            }
        }

        public int DeleteInspectionScore(string connectionString, int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { eqListId = id });
                param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                var result = conn.Execute("DeleteInspectionScore", param, commandType: CommandType.StoredProcedure);
                var returnValue = param.Get<int>("returnValue");
                return returnValue;
            }
        }

        public IEnumerable<EquipmentDetailHistory> GetFireEquipmentDetailHistory(string connectionString, string tagNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { tagNumber });
                var data = conn.Query<EquipmentDetailHistory>("GetFireEquipmentDetail", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return data;

            }
        }
        public IEnumerable<EquipmentPartHistory> GetFireEquipmentPartHistory(string connectionString, int id, string tagNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @equipmentDetailId = id, @tagNumber = tagNumber });
                var data = conn.Query<EquipmentPartHistory>("GetFireEquipmentPartByEquipmentDetailId", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return data;
            }
        }

        public IEnumerable<InspectionEquipmentTable> GetFireEquipmentPrintData (string connectionString, string equipmentCode)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { @equipmentCode = equipmentCode });
                var result = conn.Query<InspectionEquipmentTable>("GetFireEquipmentHistoryPrintData", param, commandType: CommandType.StoredProcedure);
                conn.Close();

                return result;
            }
        }

        public int SaveInspectionParts(string connectionString, EquipmentDetail equipmentDetail, string username)
        {
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                var inspectionParts = CreatePartsData(equipmentDetail.InspectionParts, username);

                conn.Open();
                DynamicParameters param = new DynamicParameters(new { inspectionParts = inspectionParts });
                var result = conn.Execute("AddInspectionScore", param, commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;
            }
        }

        public int Validate(string connectionString, string username)
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = username });
                var result = conn.Execute("AddFireEquipmentValidation", param, commandType: CommandType.StoredProcedure);

                conn.Close();

                return result;
            }
        }

		public IEnumerable<SummaryIncident> GetIncidentSummary(string connectionString)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				var result = conn.Query<SummaryIncident>("GetSummaryIncident", commandType: CommandType.StoredProcedure);
				conn.Close();

				return result;
			}
		}

		public IEnumerable<SummaryEquipmentDamage> GetEquipmentDamageSummary(string connectionString)
		{
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				var result = conn.Query<SummaryEquipmentDamage>("GetSummaryEquipmentDamage", commandType: CommandType.StoredProcedure);
				conn.Close();

				return result;
			}
		}

        public IEnumerable<SummaryUnsafeActCondition> GetUnsafeActConditionSummary(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var result = conn.Query<SummaryUnsafeActCondition>("GetSummaryUnsafeActCondition", commandType: CommandType.StoredProcedure);
                conn.Close();

                return result;
            }
        }

        private DataTable CreatePartsData(IEnumerable<InspectionEquipmentTable> data, string userName)
        {
            using (DataTable dt = new DataTable())
            {
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("EQListId", typeof(int));
                dt.Columns.Add("PartId", typeof(int));
                dt.Columns.Add("Score", typeof(int));
                dt.Columns.Add("TotalScore", typeof(int));
                dt.Columns.Add("Remark", typeof(string));
                dt.Columns.Add("ModifiedBy", typeof(string));

                foreach (var row in data)
                {
                    DataRow newDataRow = dt.NewRow();

                    newDataRow[0] = row.Id;
                    newDataRow[1] = row.EqlistId;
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
