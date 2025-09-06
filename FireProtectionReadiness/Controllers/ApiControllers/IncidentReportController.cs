using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Dapper;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace FireProtectionReadiness.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/IncidentReport/[action]")]
    public class IncidentReportController : System.Web.Http.ApiController
    {
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public IncidentReportController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }
        [HttpGet]
        [ActionName("GetAllIncidentReport")]
        public HttpResponseMessage Get()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            string userName = User.Identity.Name;
            var data = DataAccess.DbContext<DataAccess.IncidentReport>.Instance.Entity.GetAllIncident(connectionString, userName);
            return Request.CreateResponse(HttpStatusCode.OK, data);
                }

        [HttpGet]
        [ActionName("GetIncidentReport")]
        public HttpResponseMessage GetIncidentReport(int q)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.IncidentReport>.Instance.Entity.GetIncident(q, connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
                }

        [HttpPost]
        [ActionName("DeleteIncidentReport")]
        public HttpResponseMessage DeleteIncidentReport(int Id)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.IncidentReport>.Instance.Entity.DeleteIncident(Id, connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // POST: api/FireProcedure
        #region UploadFiles
        [HttpPost, ActionName("UploadIncidentReprt")]
        public async Task<HttpResponseMessage> UploadIncidentReprt()
        {
            string currentUserId = User.Identity.Name;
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
                string[] extensionArray = { ".jpg,.jpeg,.png" };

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
                string test = provider.FormData["Date"].ToString();
                //{  
                // save the file to the database  
                //}  

                try
                {
                    string connectionString = Configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        DynamicParameters param = new DynamicParameters(new { noPek = provider.FormData["NoPek"], title = provider.FormData["Title"], description = provider.FormData["Description"], function = provider.FormData["Function"]
                            , section = provider.FormData["Section"], date = provider.FormData["Date"], fileName = String.Concat(provider.FormData["Title"], sub), contentType, fileSize = fileSizeKB, data = fileBytes, userName = currentUserId });
                        //param.Add("returnValue", ParameterDirection.ReturnValue);
                        var result = conn.Execute("dbo.AddIncidentReport", param, commandType: CommandType.StoredProcedure);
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
        #region UploadFiles
        [HttpPost, ActionName("EditIncidentReport")]
        public async Task<HttpResponseMessage> EditIncidentReport()
        {

            string sub = string.Empty;
            string currentUserId = User.Identity.Name;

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
                string[] extensionArray = { ".jpg,.jpeg,.png" };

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

                try
                {
                    string connectionString = Configuration.GetConnectionString("DefaultConnection");
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        DynamicParameters param = new DynamicParameters(new
                        {
                            id = provider.FormData["Id"],
                            noPek = provider.FormData["NoPek"],
                            title = provider.FormData["Title"],
                            description = provider.FormData["Description"],
                            function = provider.FormData["Function"],
                            section = provider.FormData["Section"],
                            date = provider.FormData["Date"],
                            fileName = String.Concat(provider.FormData["Title"], sub),
                            contentType,
                            fileSize = fileSizeKB,
                            data = fileBytes,
                            userName = currentUserId
                        });
                        var result = conn.Execute("dbo.EditIncidentReport", param, commandType: CommandType.StoredProcedure);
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
    }
}