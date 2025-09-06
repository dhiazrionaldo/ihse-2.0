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
    public class Report
    {
        public object getChartIFRS(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();
                //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                var result = conn.Query<Object>("GetIFRSChart", commandType: CommandType.StoredProcedure);

                conn.Close();
                return result; ;
            }
        }

        public IEnumerable<FireShiftDailyReport> GetDataDailyReportList(string connectionString, string userName, int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName, categoryId = categoryId });
                var result = conn.Query<FireShiftDailyReport>("GetFireShiftDailyReportList", param, commandType: CommandType.StoredProcedure);

                conn.Close();
                return result;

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

        public int DeleteTrainingReport(string connectionString, int Id)
        {
            var id = Id;
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var result = connection.Execute("dbo.DeleteTrainingReport", new { Id = id }, commandType: CommandType.StoredProcedure);

                connection.Close();

                return result;

            }
        }
        public int DeleteDailyReport (string connectionString, int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { Id = id });
                var result = conn.Execute("DeleteDailyReport", param, commandType: CommandType.StoredProcedure);

                conn.Close();
                return result;

            }
        }

        public int AddDataDailyReport([FromBody] FireShiftDailyReport fireShiftDailyReport, string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                var header = CreateDailyReportHeader(fireShiftDailyReport, userName);
                var body = CreateDailyReportBody(fireShiftDailyReport);
                var footer = CreateDailyReportFooter(fireShiftDailyReport);

                conn.Open();

                DynamicParameters param = new DynamicParameters(
                    new
                    {
                        header = header,
                        body = body,
                        footer = footer
                    }
                );

                var result = conn.Execute("AddFireShiftDailyReport", param, commandType: CommandType.StoredProcedure);

                conn.Close();
                return result;

            }
        }

        public int UpdateDataDailyReport([FromBody] FireShiftDailyReport fireShiftDailyReport, string connectionString, string userName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                var header = CreateDailyReportHeader(fireShiftDailyReport, userName);
                var body = CreateDailyReportBody(fireShiftDailyReport);
                var footer = CreateDailyReportFooter(fireShiftDailyReport);
                conn.Open();

                DynamicParameters param = new DynamicParameters(
                    new
                    {
                        header = header,
                        body = body,
                        footer = footer
                    }
                );

                param.Add("@errorMsg", "", DbType.String, ParameterDirection.Output);

                var result = conn.Execute("UpdateFireShiftDailyReport", param, commandType: CommandType.StoredProcedure);
                var errorMsg = param.Get<String>("@errorMsg");
                conn.Close();
                return result;

            }
        }

        private DataTable CreateDailyReportHeader(FireShiftDailyReport header, string userName)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Shift", typeof(string));
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("Leader", typeof(string));
            dt.Columns.Add("Operator1", typeof(string));
            dt.Columns.Add("Operator2", typeof(string));
            dt.Columns.Add("Fireman", typeof(string));
            dt.Columns.Add("Helper1", typeof(string));
            dt.Columns.Add("Helper2", typeof(string));
            dt.Columns.Add("Helper3", typeof(string));
            dt.Columns.Add("ModifiedBy", typeof(string));

            DataRow newDataRow = dt.NewRow();

            newDataRow[0] = header.Id;
            newDataRow[1] = header.Shift;
            newDataRow[2] = header.Date;
            newDataRow[3] = header.Leader;
            newDataRow[4] = header.Operator1;
            newDataRow[5] = header.Operator2;
            newDataRow[6] = header.Fireman;
            newDataRow[7] = header.Helper1;
            newDataRow[8] = header.Helper2;
            newDataRow[9] = header.Helper3;
            newDataRow[10] = userName;//user login

            dt.Rows.Add(newDataRow);

            // TODO: pass dt
            return dt;

        }

        private DataTable CreateDailyReportBody(FireShiftDailyReport data)
        {
            using (DataTable dt = new DataTable())
            {
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("HeaderId", typeof(int));
                dt.Columns.Add("EQDetailId", typeof(int));
                dt.Columns.Add("EarlyTankLevel", typeof(string));
                dt.Columns.Add("LatestTankLevel", typeof(string));
                dt.Columns.Add("Time", typeof(DateTime));
                dt.Columns.Add("Area", typeof(string));
                dt.Columns.Add("Activity", typeof(string));
                dt.Columns.Add("Note", typeof(string));

                foreach (var row in data.DailyReportDetail)
                {
                    DataRow newDataRow = dt.NewRow();

                    newDataRow[0] = row.Id;
                    newDataRow[1] = row.HeaderId;
                    newDataRow[2] = row.EQDetailId;
                    newDataRow[3] = row.EarlyTankLevel;
                    newDataRow[4] = row.LatestTankLevel;
                    newDataRow[5] = row.Time;
                    newDataRow[6] = row.Area;
                    newDataRow[7] = row.Activity;
                    newDataRow[8] = row.Note;

                    dt.Rows.Add(newDataRow);
                }

                // TODO: pass dt
                return dt;
            }
        }

        private DataTable CreateDailyReportFooter(FireShiftDailyReport data)
        {
            using (DataTable dt = new DataTable())
            {
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("HeaderId", typeof(int));
                dt.Columns.Add("Item", typeof(string));
                dt.Columns.Add("BbmLevel", typeof(string));
                dt.Columns.Add("Condition", typeof(string));

                foreach (var row in data.DailyReportFooter)
                {
                    DataRow newDataRow = dt.NewRow();

                    newDataRow[0] = row.Id;
                    newDataRow[1] = row.HeaderId;
                    newDataRow[2] = row.Item;
                    newDataRow[3] = row.BbmLevel;
                    newDataRow[4] = row.Condition;

                    dt.Rows.Add(newDataRow);
                }

                // TODO: pass dt
                return dt;
            }
        }
    }
}
