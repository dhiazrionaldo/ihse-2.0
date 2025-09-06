using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Web.Http;
using System.Net.Http;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Fire_Protection_Readiness.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Dapper;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using System.Drawing;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace Fire_Protection_Readiness.Controllers
{
    public class HomeController : Controller
    {
        public IConfiguration Configuration { get; }

        public HomeController(IConfiguration configuration)
        {
            Configuration = configuration;
        }

		[Authorize]
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize]
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Procedure()
        {
            return View();
        }

		public IActionResult Human()
		{
			return View();
		}

		public IActionResult DashboardHumanReadiness()
        {
            return View();
        }
		[Authorize]
		public IActionResult DashboardEquipment()
        {
            return View();
        }
		[Authorize]
		public IActionResult DashboardSCE()
        {
            return View();
        }

        public IActionResult DashboardProcedure()
        {
            return View();
        }
		[Authorize]
		public IActionResult Equipment()
        {
            return View();
        }
		[Authorize]
		public IActionResult Validation()
        {
            return View();
        }
		[Authorize]
		public IActionResult EquipmentTotalInfoFilter()
		{
			return View();
		}
		[Authorize]
		public IActionResult SCE()
        {
            return View();
        }

        public IActionResult Print()
        {
            return View();
        }
		[Authorize]
		public IActionResult HistoryEquipment(string tagNumber)
        {
			ViewBag.TagNumber = tagNumber;   
            return View();
        }
		[Authorize]
		public IActionResult HistorySCE(string tagNumber)
        {
            ViewBag.TagNumber = tagNumber;
            return View();
        }
		[Authorize]
		public IActionResult HistoryHuman()
        {
            return View();
        }
		[Authorize]
		public IActionResult DailyReport()
        {
            return View();
        }
		[Authorize]
		public IActionResult ActionReport()
        {
            return View();
        }
		[Authorize]
		public IActionResult TrainingReport()
        {
            return View();
        }
		[Authorize]
		public IActionResult Reminder()
        {
            return View();
        }
		[Authorize]
		public IActionResult IncidentReport()
        {
            return View();
        }
		[Authorize]
		public IActionResult IncidentReportNew()
        {
            return View();
        }
		[Authorize]
		public IActionResult UnsafeActCondition()
        {
            return View();
        }
		[Authorize]
		public IActionResult FireEquipmentDamageReport()
        {
            return View();
        }

        [HttpPost]
		public IActionResult AddHumanReadiness(HumanReadiness humanReadiness)
		{
			try
			{
				string userName = User.Identity.Name;  //UserName
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
				if (FireProtectionReadiness.DataAccess.Human.InsertHumanReadiness(connectionString, humanReadiness, userName) > 0)
				{
					return RedirectToAction("Human", "Home");
				}

				return RedirectToAction("Human", "Home");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        public ActionResult FireDamageHistory(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            DynamicParameters param = new DynamicParameters(new { id });

            var result = SqlMapper.QueryMultiple(conn, "dbo.GetEquipmentDamageReportHistory", param, commandType: CommandType.StoredProcedure);
            FireEquipmentDamageReportreHistoryList history = new FireEquipmentDamageReportreHistoryList();

            //Assigning each Multiple tables data to specific single model class  
            history.FireDamage = result.Read<FireEquipmentDamageReport>().ToList();
            history.FireDamageHistory = result.Read<FireEquipmentDamageReportHistory>().ToList();

            conn.Close();
            return View (history);
        }
        public FileResult GetFileFireProcedure(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<FireProcedure>("GetFileFireProcedure", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }
            
        }

        //New Incident Report
        public ActionResult IncidentReportNewHistory(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            DynamicParameters param = new DynamicParameters(new { id });

            var result = SqlMapper.QueryMultiple(conn, "dbo.GetIncidentReportNewHistory", param, commandType: CommandType.StoredProcedure);
            IncidentReportNewHistoryList history = new IncidentReportNewHistoryList();

            //Assigning each Multiple tables data to specific single model class  
            history.IncidentReportNew = result.Read<IncidentReportNew>().ToList();
            history.IncidentReportNewHistory = result.Read<IncidentReportNewHistory>().ToList();

            conn.Close();
            return View(history);
        }

		//Unsafe Act Condition Report
		public ActionResult UnsafeActConditionHistory(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			SqlConnection conn = new SqlConnection(connectionString);
			conn.Open();
			DynamicParameters param = new DynamicParameters(new { id });

			var result = SqlMapper.QueryMultiple(conn, "dbo.GetUnsafeActConditionHistory", param, commandType: CommandType.StoredProcedure);
			UnsafeActConditionHistoryList history = new UnsafeActConditionHistoryList();

			//Assigning each Multiple tables data to specific single model class  
			history.UnsafeActCondition = result.Read<UnsafeActCondition>().ToList();
			history.UnsafeActConditionHistory = result.Read<UnsafeActConditionHistory>().ToList();

			conn.Close();
			return View(history);
		}

		public FileResult GetFileDailyReport(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				//open connection;
				conn.Open();

				DynamicParameters param = new DynamicParameters(new { id });
				var result = conn.Query<FireProcedure>("[GetFileDailyReport]", param, commandType: CommandType.StoredProcedure);
				var file = result.FirstOrDefault();
				conn.Close();

				return File(file.Data, file.ContentType, file.FileName);
			}

		}

        public FileResult GetFileIncidentReport(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<IncidentReport>("dbo.GetFileIncidentReport", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

        public FileResult GetFileDamageReport(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<IncidentReport>("dbo.GetFileDamageReport", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

		public FileResult GetFileDamageReportHistory(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				//open connection;
				conn.Open();

				DynamicParameters param = new DynamicParameters(new { id });
				var result = conn.Query<IncidentReport>("dbo.GetFileDamageReportHistory", param, commandType: CommandType.StoredProcedure);
				var file = result.FirstOrDefault();
				conn.Close();

				return File(file.Data, file.ContentType, file.FileName);
			}

		}

        //Incident Report New
        public FileResult GetFileIncidentReportNew(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<IncidentReportNew>("dbo.GetFileIncidentReportNew", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

		public FileResult GetFileIncidentReportNewHistory(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<IncidentReportNew>("dbo.GetFileIncidentReportNewHistory", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

		//Unsafe Act Condition New
		public FileResult GetFileUnsafeActCondition(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				//open connection;
				conn.Open();

				DynamicParameters param = new DynamicParameters(new { id });
				var result = conn.Query<UnsafeActCondition>("dbo.GetFileUnsafeActCondition", param, commandType: CommandType.StoredProcedure);
				var file = result.FirstOrDefault();
				conn.Close();

				return File(file.Data, file.ContentType, file.FileName);
			}

		}

		public FileResult GetFileUnsafeActConditionHistory(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				//open connection;
				conn.Open();

				DynamicParameters param = new DynamicParameters(new { id });
				var result = conn.Query<UnsafeActCondition>("dbo.GetFileUnsafeActConditionHistory", param, commandType: CommandType.StoredProcedure);
				var file = result.FirstOrDefault();
				conn.Close();

				return File(file.Data, file.ContentType, file.FileName);
			}

		}

		public FileResult GetFileActionReport(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<FireProcedure>("GetFileActionReport", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

        public FileResult GetFileTrainingReport(int id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { id });
                var result = conn.Query<FireProcedure>("GetFileTrainingReport", param, commandType: CommandType.StoredProcedure);
                var file = result.FirstOrDefault();
                conn.Close();

                return File(file.Data, file.ContentType, file.FileName);
            }

        }

        public FileResult GenerateReport()
        {
            IEnumerable<FireProcedure> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                var result = conn.QueryMultiple("GetFireProcedure", commandType: CommandType.StoredProcedure);
                var dataSummary = result.Read<Object>();
                dataList = result.Read<FireProcedure>();

                conn.Close();

            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("FireProcedure");
                ws.Cells.Style.Font.Size = 11; //Default font size for whole sheet
                ws.Cells.Style.Font.Name = "Calibri"; //Default Font name for whole sheet    

                ws.Cells["A1"].Value = "No";
                ws.Cells["B1"].Value = "Name";
                ws.Cells["C1"].Value = "Extension";
                ws.Cells["D1"].Value = "Category";
                ws.Cells["E1"].Value = "Last Modified By";
                ws.Cells["F1"].Value = "Last Modified Date";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = data.DocNo;
                    ws.Cells[String.Concat("B", i)].Value = data.FileName;
                    ws.Cells[String.Concat("C", i)].Value = data.ContentType;
                    ws.Cells[String.Concat("D", i)].Value = data.CategoryName;
                    ws.Cells[String.Concat("E", i)].Value = data.ModifiedBy;
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");

                    ws.Cells[String.Concat("A", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("B", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("C", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("D", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("E", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("F", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();

                return File(pck.GetAsByteArray(), "application/octet-stream", "FireProcedure.xlsx");
            }
        }

        public FileResult GenerateActionReport()
        {
            IEnumerable<FireProcedure> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                var result = conn.QueryMultiple("GetActionReport", commandType: CommandType.StoredProcedure);
                var dataSummary = result.Read<Object>();
                dataList = result.Read<FireProcedure>();

                conn.Close();

            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("ActionReport");
                ws.Cells.Style.Font.Size = 11; //Default font size for whole sheet
                ws.Cells.Style.Font.Name = "Calibri"; //Default Font name for whole sheet    

                ws.Cells["A1"].Value = "No";
                ws.Cells["B1"].Value = "Name";
                ws.Cells["C1"].Value = "Extension";
                ws.Cells["D1"].Value = "Category";
                ws.Cells["E1"].Value = "Last Modified By";
                ws.Cells["F1"].Value = "Last Modified Date";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = data.DocNo;
                    ws.Cells[String.Concat("B", i)].Value = data.FileName;
                    ws.Cells[String.Concat("C", i)].Value = data.ContentType;
                    ws.Cells[String.Concat("D", i)].Value = data.CategoryName;
                    ws.Cells[String.Concat("E", i)].Value = data.ModifiedBy;
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");

                    ws.Cells[String.Concat("A", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("B", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("C", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("D", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("E", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("F", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();

                return File(pck.GetAsByteArray(), "application/octet-stream", "ActionReport.xlsx");
            }
        }

        public FileResult GenerateTrainingReport(string year, int categoryId)
        {
            IEnumerable<FireProcedure> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //open connection;
                conn.Open();

                DynamicParameters param = new DynamicParameters(new { year = year, categoryId = categoryId });
                var result = conn.QueryMultiple("GetTrainingReport", param, commandType: CommandType.StoredProcedure);
                var dataSummary = result.Read<Object>();
                dataList = result.Read<FireProcedure>();

                conn.Close();

            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pck = new ExcelPackage();
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("TrainingReport");
                ws.Cells.Style.Font.Size = 11; //Default font size for whole sheet
                ws.Cells.Style.Font.Name = "Calibri"; //Default Font name for whole sheet    

                ws.Cells["A1"].Value = "No";
                ws.Cells["B1"].Value = "Name";
                ws.Cells["C1"].Value = "Extension";
                ws.Cells["D1"].Value = "Category";
                ws.Cells["E1"].Value = "Last Modified By";
                ws.Cells["F1"].Value = "Last Modified Date";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = (i - 1);
                    ws.Cells[String.Concat("B", i)].Value = data.FileName;
                    ws.Cells[String.Concat("C", i)].Value = data.ContentType;
                    ws.Cells[String.Concat("D", i)].Value = data.CategoryName;
                    ws.Cells[String.Concat("E", i)].Value = data.ModifiedBy;
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");

                    ws.Cells[String.Concat("A", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("B", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("C", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("D", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("E", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[String.Concat("F", i)].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();

                return File(pck.GetAsByteArray(), "application/octet-stream", "TrainingReport.xlsx");
            }
        }

        public FileResult GenerateHumanReport()
        {
            IEnumerable<HumanReadiness> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var result = conn.Query<HumanReadiness>("GetHumanReadiness", commandType: CommandType.StoredProcedure);
                dataList = result;
                conn.Close();
            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add("Human Readiness");

                ws.Cells.Style.Font.Size = 11;
                ws.Cells.Style.Font.Name = "Calibri";

                ws.Cells["A1"].Value = "NIP";
                ws.Cells["B1"].Value = "Name";
                ws.Cells["C1"].Value = "Position";
                ws.Cells["D1"].Value = "Phone Number";
                ws.Cells["E1"].Value = "Last Modified Date";
                ws.Cells["F1"].Value = "Last Modified By";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["B1"].Style.Font.Bold = true;
                ws.Cells["C1"].Style.Font.Bold = true;
                ws.Cells["D1"].Style.Font.Bold = true;
                ws.Cells["E1"].Style.Font.Bold = true;
                ws.Cells["F1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["B1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["C1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["D1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["E1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;


                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:F1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                //set looping data row start
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = data.NIP;
                    ws.Cells[String.Concat("B", i)].Value = data.Name;
					ws.Cells[String.Concat("D", i)].Value = data.PhoneNumber;
                    //set Position name
                    if (data.Position == 1)
                    {
						ws.Cells[String.Concat("C", i)].Value = "Fireman";
                    }
                    else if (data.Position == 2)
                    {
						ws.Cells[String.Concat("C", i)].Value = "Fireman";
                    }
                    else
                    {
						ws.Cells[String.Concat("C", i)].Value = "Fireman";
                    }

                    //set Education Level name
					//if (data.Position == 1)
					//               {
					//                   ws.Cells[String.Concat("D", i)].Value = "SMA";
					//               }
					//               else if (data.Position == 2)
					//               {
					//                   ws.Cells[String.Concat("D", i)].Value = "D3";
					//               }
					//               else
					//               {
					//                   ws.Cells[String.Concat("D", i)].Value = "S1";
					//               }
                    ws.Cells[String.Concat("E", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedBy;

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();

                ws.Column(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(4).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                return File(pack.GetAsByteArray(), "application/octet-stream", "HumanReadiness_" + DateTime.Now.ToString("ddMMMyyyy") + ".xlsx");

            }
        }

        public FileResult GenerateFireEquipmentReport(string tagNumber)
        {
            IEnumerable<EquipmentDetailHistory> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

				//DynamicParameters param = new DynamicParameters(new { tagNumber });
				var result = conn.Query<EquipmentDetailHistory>("GetFireEquipmentDetailDownload", commandType: CommandType.StoredProcedure);
                dataList = result;
                conn.Close();
            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add("Fire Equipment");

                ws.Cells.Style.Font.Size = 11;
                ws.Cells.Style.Font.Name = "Calibri";

                ws.Cells["A1"].Value = "Equipment Code";
                ws.Cells["B1"].Value = "Equipment Name";
                ws.Cells["C1"].Value = "Tag Number";
                ws.Cells["D1"].Value = "Total Score";
                ws.Cells["E1"].Value = "Remark";
                ws.Cells["F1"].Value = "Last Modified By";
                ws.Cells["G1"].Value = "Last Modified Date";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["G1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["B1"].Style.Font.Bold = true;
                ws.Cells["C1"].Style.Font.Bold = true;
                ws.Cells["D1"].Style.Font.Bold = true;
                ws.Cells["E1"].Style.Font.Bold = true;
                ws.Cells["F1"].Style.Font.Bold = true;
                ws.Cells["G1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["B1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["C1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["D1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["E1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["G1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;


                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:G1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:G1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:G1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                //set looping data row start
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = data.EquipmentCode;
                    ws.Cells[String.Concat("B", i)].Value = data.EquipmentName;
                    ws.Cells[String.Concat("C", i)].Value = data.TagNumber;
                    ws.Cells[String.Concat("D", i)].Value = data.TotalScore;
                    ws.Cells[String.Concat("E", i)].Value = data.Remark;
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedBy;
                    ws.Cells[String.Concat("G", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();
                ws.Column(7).AutoFit();

                ws.Column(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(4).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(6).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(7).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                return File(pack.GetAsByteArray(), "application/octet-stream", "FireEquipment_" + DateTime.Now.ToString("ddMMMyyyy") + ".xlsx");

            }
        }

        public FileResult GenerateSCEEquipmentReport(string tagNumber)
        {
            IEnumerable<SCEDetailHistory> dataList;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                //DynamicParameters param = new DynamicParameters(new { tagNumber });
                var result = conn.Query<SCEDetailHistory>("GetSCEEquipmentDetailDownload", commandType: CommandType.StoredProcedure);
                dataList = result;
                conn.Close();
            }

            var memoryStream = new MemoryStream();

            using (var excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add("SCE Equipment");

                ws.Cells.Style.Font.Size = 11;
                ws.Cells.Style.Font.Name = "Calibri";

                ws.Cells["A1"].Value = "SCE Code";
                ws.Cells["B1"].Value = "SCE Name";
                ws.Cells["C1"].Value = "Tag Number";
                ws.Cells["D1"].Value = "Total Score";
                ws.Cells["E1"].Value = "Remark";
                ws.Cells["F1"].Value = "Last Modified By";
                ws.Cells["G1"].Value = "Last Modified Date";

                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["B1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["C1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["D1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["E1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["F1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["G1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["B1"].Style.Font.Bold = true;
                ws.Cells["C1"].Style.Font.Bold = true;
                ws.Cells["D1"].Style.Font.Bold = true;
                ws.Cells["E1"].Style.Font.Bold = true;
                ws.Cells["F1"].Style.Font.Bold = true;
                ws.Cells["G1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["B1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["C1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["D1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["E1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["F1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Cells["G1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;


                ws.Cells["A1"].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                ws.Cells["A1:G1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells["A1:G1"].Style.Fill.BackgroundColor.SetColor(Color.SkyBlue);
                ws.Cells["A1:G1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                //set looping data row start
                int i = 2;
                foreach (var data in dataList)
                {
                    ws.Cells[String.Concat("A", i)].Value = data.SCECode;
                    ws.Cells[String.Concat("B", i)].Value = data.SCEName;
                    ws.Cells[String.Concat("C", i)].Value = data.TagNumber;
                    ws.Cells[String.Concat("D", i)].Value = data.TotalScore;
                    ws.Cells[String.Concat("E", i)].Value = data.Remark;
                    ws.Cells[String.Concat("F", i)].Value = data.ModifiedBy;
                    ws.Cells[String.Concat("G", i)].Value = data.ModifiedDate.ToString("dd MMM yyyy");

                    i++;
                }

                ws.Column(1).AutoFit();
                ws.Column(2).AutoFit();
                ws.Column(3).AutoFit();
                ws.Column(4).AutoFit();
                ws.Column(5).AutoFit();
                ws.Column(6).AutoFit();
                ws.Column(7).AutoFit();

                ws.Column(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(4).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(6).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                ws.Column(7).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                return File(pack.GetAsByteArray(), "application/octet-stream", "SCEEquipment_" + DateTime.Now.ToString("ddMMMyyyy") + ".xlsx");

            }
        }

        public async Task<FileResult> Help()
		{
			string contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; /*for docx*/
			string helpFileName = "ManualBook.docx";
			var helpFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", helpFileName);

			var memory = new MemoryStream();
			using (var stream = new FileStream(helpFilePath, FileMode.Open))
			{
				await stream.CopyToAsync(memory);
        }
			memory.Position = 0;

			return File(memory, contentType, helpFileName);
		}
    }
}
