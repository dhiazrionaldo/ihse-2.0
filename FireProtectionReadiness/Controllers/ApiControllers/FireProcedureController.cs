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
    [Route("api/FireProcedure/[action]")]
    public class FireProcedureController : ApiController
    {
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public FireProcedureController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }

        // GET: api/FireProcedure
        [HttpGet]
        [ActionName("GetFireProcedureIFRS")]
        public HttpResponseMessage GetFireProcedureIFRS()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.GetFireProcedureIfrs(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

        // GET: api/FireProcedure/5
        [HttpGet]
        [ActionName("GetDataFireProcedure")]
        public HttpResponseMessage GetDataFireProcedure()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.GetFireProcedure(connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [ActionName("GetDataFireProcedureSummary")]
        public HttpResponseMessage GetDataFireProcedureSummary()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.GetFireProcedureSummary(connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [ActionName("GetCategoryFireProcedure")]
        public HttpResponseMessage GetCategoryFireProcedure()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.GetCategoryFireProcedure(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
            }
        }

		[HttpGet]
		[ActionName("GetCategoryTraining")]
		public HttpResponseMessage GetCategoryTraining()
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.GetCategoryTraining(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
				}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.Forbidden, e.Message);
			}
		}
		// POST: api/FireProcedure
		#region UploadFiles
		[HttpPost, ActionName("UploadFireProcedure")]
        public async Task<HttpResponseMessage> UploadFireProcedure()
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

                    if (Int32.Parse(provider.FormData["Id"]) == 0)
                    {
                try
                {
                            string userName = User.Identity.Name;   //UserName
                    string connectionString = Configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                                DynamicParameters param = new DynamicParameters(new { docNo = provider.FormData["DocNo"], docName = provider.FormData["DocName"], categoryId = provider.FormData["CategoryId"], level = provider.FormData["Level"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userName });
                        var result = conn.Execute("AddFireProcedure", param, commandType: CommandType.StoredProcedure);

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
                            string userName = User.Identity.Name;   //UserName
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { id = provider.FormData["Id"], docNo = provider.FormData["DocNo"], docName = provider.FormData["DocName"], categoryId = provider.FormData["CategoryId"], level = provider.FormData["Level"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userName });
                                var result = conn.Execute("UpdateFireProcedure", param, commandType: CommandType.StoredProcedure);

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

                    if (Int32.Parse(provider.FormData["Id"]) == 0)
                    {
                        try
                        {
                            string userName = User.Identity.Name;   //UserName
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { docNo = provider.FormData["DocNo"], docName = provider.FormData["DocName"], categoryId = provider.FormData["CategoryId"], level = provider.FormData["Level"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userName });
                                var result = conn.Execute("AddFireProcedure", param, commandType: CommandType.StoredProcedure);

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
                            string userName = User.Identity.Name;   //UserName
                            string connectionString = Configuration.GetConnectionString("DefaultConnection");
                            using (SqlConnection conn = new SqlConnection(connectionString))
                            {
                                conn.Open();
                                DynamicParameters param = new DynamicParameters(new { id = provider.FormData["Id"], docNo = provider.FormData["DocNo"], docName = provider.FormData["DocName"], categoryId = provider.FormData["CategoryId"], level = provider.FormData["Level"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userName });
                                var result = conn.Execute("UpdateFireProcedure", param, commandType: CommandType.StoredProcedure);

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

        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }
        
        // DELETE: api/ApiWithActions/5
		[HttpPost]
		[ActionName("DeleteProcedure")]
		public HttpResponseMessage DeleteProcedure(int Id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			try
			{
				if (connectionString != null)
				{
                    var data = DataAccess.DbContext<DataAccess.FireProcedure>.Instance.Entity.DeleteProcedure(connectionString, Id);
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
    }
}
