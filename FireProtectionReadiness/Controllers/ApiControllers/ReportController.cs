using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Dapper;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace FireProtectionReadiness.Controllers.ApiControllers
{
    [Route("api/Report/[action]")]
    public class ReportController : ApiController
    {
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public ReportController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }
        // GET: api/FireProcedure

        [HttpGet]
        [ActionName("getChartIFRS")]
        public HttpResponseMessage getChartIFRS()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.getChartIFRS(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, result);            
                }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        // GET: api/FireProcedure/5
        [HttpGet]
        [ActionName("GetDataActionReport")]
        public HttpResponseMessage GetDataActionReport()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    //DynamicParameters param = new DynamicParameters(new { Location_param = location });
                    var result = conn.QueryMultiple("GetActionReport", commandType: CommandType.StoredProcedure);
                    var dataSummary = result.Read<Object>();
                    var dataList = result.Read<FireProcedure>();

                    conn.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, Tuple.Create(dataSummary, dataList));

                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpGet("{year}/{categoryId}")]
        [ActionName("GetDataTrainingReport")]
        public HttpResponseMessage GetDataTrainingReport(string year, int categoryId)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();
                    string userName = User.Identity.Name;
                    DynamicParameters param = new DynamicParameters(new { year = year, categoryId = categoryId , userName = userName});
                    var result = conn.QueryMultiple("GetTrainingReport", param, commandType: CommandType.StoredProcedure);
                    var dataSummary = result.Read<Object>();
                    var dataList = result.Read<FireProcedure>();

                    conn.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, Tuple.Create(dataSummary, dataList));

                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpGet]
        [ActionName("GetDataTrainingReportYear")]
        public HttpResponseMessage GetDataTrainingReportYear()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    var result = conn.QueryMultiple("GetTrainingReportYear", commandType: CommandType.StoredProcedure);
                    var dataYear = result.Read<Object>();

                    conn.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, dataYear);

                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpGet("{selectedMonth}")]
		[ActionName("GetSearchDataTrainingReport")]
		public HttpResponseMessage GetSearchDataTrainingReport(string selectedMonth)
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					//open connection;
					conn.Open();

					DynamicParameters param = new DynamicParameters(new { selectedMonth = selectedMonth });
					var result = conn.QueryMultiple("GetSearchTrainingReport", param ,commandType: CommandType.StoredProcedure);
					var dataSummary = result.Read<Object>();
					var dataList = result.Read<FireProcedure>();

					conn.Close();
					return Request.CreateResponse(HttpStatusCode.OK, Tuple.Create(dataSummary, dataList));

				}
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
			}
		}

        [HttpGet("{CategoryId}")]
        [ActionName("GetDataDailyReportList")]
        public HttpResponseMessage GetDataDailyReportList(int categoryId)
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.GetDataDailyReportList(connectionString, userName, categoryId);
                return Request.CreateResponse(HttpStatusCode.OK, result);                
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpGet("{id}")]
        [ActionName("GetDataDailyReportDetail")]
        public HttpResponseMessage GetDataDailyReportDetail(int id)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //open connection;
                    conn.Open();

                    DynamicParameters param = new DynamicParameters(new { Id = id });
                    var result = conn.QueryMultiple("GetFireShiftDailyReportDetail", param, commandType: CommandType.StoredProcedure);
                    var header = result.Read<FireShiftDailyReport>().FirstOrDefault();
                    var body = result.Read<FireShiftDailyReportDetail>();
                    var footer = result.Read<FireShiftDailyReportFooter>();

                    conn.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, Tuple.Create(header, body, footer));

                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpGet]
        [ActionName("GetCategoryFireProcedure")]
        public HttpResponseMessage GetCategoryFireProcedure()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.GetCategoryFireProcedure(connectionString);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpPost]
        [ActionName("AddDataDailyReport")]
        public HttpResponseMessage AddDataDailyReport([FromBody] FireShiftDailyReport fireShiftDailyReport)
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.AddDataDailyReport(fireShiftDailyReport, connectionString, userName);
                    return Request.CreateResponse(HttpStatusCode.OK, result);

                }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        [HttpPost]
        [ActionName("UpdateDataDailyReport")]
        public HttpResponseMessage UpdateDataDailyReport([FromBody] FireShiftDailyReport fireShiftDailyReport)
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.UpdateDataDailyReport(fireShiftDailyReport, connectionString, userName);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

		#region UploadFilesDailyReport
		[HttpPost, ActionName("UploadFileDailyReport")]
		public async Task<HttpResponseMessage> UploadFileDailyReport()
        {

            string sub = string.Empty;
			string userName = User.Identity.Name;   //UserName

            if (!Request.Content.IsMimeMultipartContent())
            {
                return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "This is not Mime Multipart Content");
            }

            //get the path where content of MIME multipart body parts are written to  
            if (!Directory.Exists(Path.Combine(_env.ContentRootPath, "App_Data/Uploads")))
            {
                // Try to create the directory.
                Directory.CreateDirectory(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            }
            var provider = new MultipartFormDataStreamProvider(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            try
            {
                //read multi part data  
                await Request.Content.ReadAsMultipartAsync(provider);

                //get the file name from returned data  
                string uploadedFileName = provider.FileData.First().Headers.ContentDisposition.FileName;
                if (uploadedFileName.Length == 0)
                {
					return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "Excel file not found");
                }

                string uploadedFileNameWithBackSlash = uploadedFileName.LastIndexOf("\\").ToString();

                int position = uploadedFileName.LastIndexOf('\\');


                string fileNameext = string.Empty;
                var fileNameRaw = uploadedFileName.Substring(uploadedFileName.LastIndexOf(("\\")) + 1);

                int fileExtPos = fileNameRaw.LastIndexOf(".");

                if (fileExtPos >= 0)
                    fileNameext = (fileNameRaw.Substring(fileExtPos, (fileNameRaw.Length - fileExtPos))).Replace("\"", "");

                sub = fileNameext;
                //check file is image type  
				string[] extensionArray = { ".xls,.xlsx" };

                List<string> extentions = extensionArray.FirstOrDefault().Split(',').Where(c => c.Equals(sub.ToLower())).ToList();
                if (extentions.Count == 0)
                {
                    return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "file not supported");
                }

                string fileName = provider.FileData.First().Headers.ContentDisposition.FileName.Replace("\"", "");
                string contentType = provider.FileData.First().Headers.ContentType.MediaType;

                FileStream stream = File.OpenRead(provider.FileData.First().LocalFileName);
                byte[] fileBytes = new byte[stream.Length];
                double fileSizeKB = stream.Length / 1024;

                stream.Read(fileBytes, 0, fileBytes.Length);
                stream.Close();

                //{  
                // save the file to the database  
                //}  

                try
                {
                    string connectionString = Configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
						DynamicParameters param = new DynamicParameters(new { headerId = provider.FormData["HeaderId"], fileName = fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userName = userName });
                        //param.Add("returnValue", ParameterDirection.ReturnValue);
						var result = conn.Execute("AddFileDailyReport", param, commandType: CommandType.StoredProcedure);
                        //var returnValue = param.Get<int>("returnValue");


                        conn.Close();
                    }
                }
                catch (Exception e)
                {
                    return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
                }


                ////delete temp file  
                if (File.Exists(provider.FileData.First().LocalFileName))
                {
                    File.Delete(provider.FileData.First().LocalFileName);
                }

				response = Request.CreateResponse(HttpStatusCode.OK, "Success!");
            }
            catch (Exception ex)
            {
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return response;
        }
		#endregion

		// POST: api/FireProcedure
		#region UploadFilesActionReport
		[HttpPost, ActionName("UploadActionReport")]
        public async Task<HttpResponseMessage> UploadActionReport()
        {

            string sub = string.Empty;

            if (!Request.Content.IsMimeMultipartContent())
            {
                return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "This is not Mime Multipart Content");
            }

            //get the path where content of MIME multipart body parts are written to  
            if (!Directory.Exists(Path.Combine(_env.ContentRootPath, "App_Data/Uploads")))
            {
                // Try to create the directory.
                Directory.CreateDirectory(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            }
            var provider = new MultipartFormDataStreamProvider(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            try
            {
                //read multi part data  
                await Request.Content.ReadAsMultipartAsync(provider);

                //get the file name from returned data  
                string uploadedFileName = provider.FileData.First().Headers.ContentDisposition.FileName;
                if (uploadedFileName.Length == 0)
                {
                    return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "Image file not found");
                }

                string uploadedFileNameWithBackSlash = uploadedFileName.LastIndexOf("\\").ToString();

                int position = uploadedFileName.LastIndexOf('\\');


                string fileNameext = string.Empty;
                var fileNameRaw = uploadedFileName.Substring(uploadedFileName.LastIndexOf(("\\")) + 1);

                int fileExtPos = fileNameRaw.LastIndexOf(".");

                if (fileExtPos >= 0)
                    fileNameext = (fileNameRaw.Substring(fileExtPos, (fileNameRaw.Length - fileExtPos))).Replace("\"", "");

                sub = fileNameext;
                //check file is image type  
                string[] extensionArray = { ".doc,.docx,.xls,.xlsx,.ppt,.pptx,.pdf,.txt" };

                List<string> extentions = extensionArray.FirstOrDefault().Split(',').Where(c => c.Equals(sub.ToLower())).ToList();
                if (extentions.Count == 0)
                {
                    return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "file not supported");
                }

                string fileName = provider.FileData.First().Headers.ContentDisposition.FileName.Replace("\"", "");
                string contentType = provider.FileData.First().Headers.ContentType.MediaType;

                FileStream stream = File.OpenRead(provider.FileData.First().LocalFileName);
                byte[] fileBytes = new byte[stream.Length];
                double fileSizeKB = stream.Length / 1024;

                stream.Read(fileBytes, 0, fileBytes.Length);
                stream.Close();

                //{  
                // save the file to the database  
                //}  

                try
                {
                    string connectionString = Configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        DynamicParameters param = new DynamicParameters(new { docNo = provider.FormData["DocNo"], categoryId = provider.FormData["CategoryId"], fileName = String.Concat(provider.FormData["DocName"], sub), contentType, fileSize = fileSizeKB, data = fileBytes, userName = User.Identity.Name });
                        //param.Add("returnValue", ParameterDirection.ReturnValue);
                        var result = conn.Execute("AddActionReport", param, commandType: CommandType.StoredProcedure);
                        //var returnValue = param.Get<int>("returnValue");


                        conn.Close();
                    }
                }
                catch (Exception e)
                {
                    return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
                }


                ////delete temp file  
                if (File.Exists(provider.FileData.First().LocalFileName))
                {
                    File.Delete(provider.FileData.First().LocalFileName);
                }

                response = Request.CreateResponse(HttpStatusCode.OK, "Success!");
            }
            catch (Exception ex)
            {
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return response;
        }

        [HttpPost, ActionName("UploadTrainingReport")]
        public async Task<HttpResponseMessage> UploadTrainingReport()
        {

            string sub = string.Empty;
            string fileName = "";
            string contentType = "";
            byte[] fileBytes = new byte[0];
            double fileSizeKB = 0;

            if (!Request.Content.IsMimeMultipartContent())
        {
                return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "This is not Mime Multipart Content");
        }

            //get the path where content of MIME multipart body parts are written to  
            if (!Directory.Exists(Path.Combine(_env.ContentRootPath, "App_Data/Uploads")))
            {
                // Try to create the directory.
                Directory.CreateDirectory(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            }
            var provider = new MultipartFormDataStreamProvider(Path.Combine(_env.ContentRootPath, "App_Data/Uploads"));
            try
            {
                //read multi part data  
                await Request.Content.ReadAsMultipartAsync(provider);

                //get the file name from returned data  
                if (provider.FileData.Count > 0)
                {
                    string uploadedFileName = provider.FileData.First().Headers.ContentDisposition.FileName;
                    if (uploadedFileName.Length == 0)
        {
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "file not found");
        }

                    string uploadedFileNameWithBackSlash = uploadedFileName.LastIndexOf("\\").ToString();

                    int position = uploadedFileName.LastIndexOf('\\');


                    string fileNameext = string.Empty;
                    var fileNameRaw = uploadedFileName.Substring(uploadedFileName.LastIndexOf(("\\")) + 1);

                    int fileExtPos = fileNameRaw.LastIndexOf(".");

                    if (fileExtPos >= 0)
                        fileNameext = (fileNameRaw.Substring(fileExtPos, (fileNameRaw.Length - fileExtPos))).Replace("\"", "");

                    sub = fileNameext;
                    //check file is image type  
                    string[] extensionArray = { ".doc,.docx,.xls,.xlsx,.ppt,.pptx,.pdf,.txt" };

                    List<string> extentions = extensionArray.FirstOrDefault().Split(',').Where(c => c.Equals(sub.ToLower())).ToList();
                    if (extentions.Count == 0)
        {
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, "file not supported");
                    }

                    fileName = provider.FileData.First().Headers.ContentDisposition.FileName.Replace("\"", "");
                    contentType = provider.FileData.First().Headers.ContentType.MediaType;

                    FileStream stream = File.OpenRead(provider.FileData.First().LocalFileName);
                    fileBytes = new byte[stream.Length];
                    fileSizeKB = stream.Length / 1024;

                    stream.Read(fileBytes, 0, fileBytes.Length);
                    stream.Close();

                    //{  
                    // save the file to the database  
                    //}  
                    DateTime fromDate = Convert.ToDateTime(provider.FormData["Date"]).Date;
                    if (Int32.Parse(provider.FormData["Id"]) == 0)
                    {
                        try
                        {
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { date = fromDate, categoryId = provider.FormData["CategoryId"], fileName = provider.FormData["DocName"], contentType, fileSize = fileSizeKB, data = fileBytes, userName = User.Identity.Name });
                                var result = conn.Execute("AddTrainingReport", param, commandType: CommandType.StoredProcedure);


                                conn.Close();
        }
                        }
                        catch (Exception e)
                        {
                            return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { id = provider.FormData["Id"], date = fromDate, categoryId = provider.FormData["CategoryId"], fileName = provider.FormData["DocName"], contentType, fileSize = fileSizeKB, data = fileBytes, userName = User.Identity.Name });
                                var result = conn.Execute("UpdateTrainingReport", param, commandType: CommandType.StoredProcedure);


                                conn.Close();
                            }
                        }
                        catch (Exception e)
        {
                            return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
                        }
                    }

                    ////delete temp file  
                    if (File.Exists(provider.FileData.First().LocalFileName))
            {
                        File.Delete(provider.FileData.First().LocalFileName);
                    }
                }
                else
                {
                    //{  
                    // update without file to the database  
                    //}  
                    DateTime fromDate = Convert.ToDateTime(provider.FormData["Date"]).Date;
                    if(Int32.Parse(provider.FormData["Id"]) > 0)
                    {
                        try
                        {
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { id = provider.FormData["Id"], date = fromDate, categoryId = provider.FormData["CategoryId"], fileName = provider.FormData["DocName"], contentType, fileSize = fileSizeKB, data = fileBytes, userName = User.Identity.Name });
                                var result = conn.Execute("UpdateTrainingReport", param, commandType: CommandType.StoredProcedure);


                                conn.Close();
                            }
                        }
                        catch (Exception e)
                {
                            return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
                        }
                    }

                }

                response = Request.CreateResponse(HttpStatusCode.OK, "Success!");
            }
            catch (Exception ex)
            {
                response = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return response;
        }

		#endregion



		// PUT: api/FireProcedure/5
		[HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

		[HttpPost]
		[ActionName("DeleteTrainingReport")]
		public HttpResponseMessage DeleteTrainingReport(int Id)
            {

            try
			{
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                if (connectionString != null)
				{
                    var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.DeleteTrainingReport(connectionString, Id);
                    return this.Request.CreateResponse(HttpStatusCode.OK, "Success!");                  
				}
				else
				{
					return this.Request.CreateResponse(HttpStatusCode.BadRequest, "Unknown application");
				}
			}
			catch (SqlException sqlEx)
                {

				if (sqlEx.ErrorCode == -2146232060) // timeout
				{
					return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
				}
				return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
			}
			catch (Exception ex)
			{

				return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
			}
                }

		// DELETE: api/ApiWithActions/5
		[HttpDelete("{id}"), ActionName("DeleteDailyReport")]
        public HttpResponseMessage DeleteDailyReport(int id)
        {
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.Report>.Instance.Entity.DeleteDailyReport(connectionString, id);
                return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }
    }
}
