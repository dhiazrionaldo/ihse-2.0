using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Fire_Protection_Readiness.Models;
using Fire_Protection_Readiness.Data.Migrations;

namespace FireProtectionReadiness.Controllers.ApiControllers
{
	[Route("api/MasterSetting/[action]")]
	public class MasterSettingController : ApiController
    {
        
        // Get Config
        public IConfiguration Configuration { get; }
		private IHostingEnvironment _env;
		HttpResponseMessage response = new HttpResponseMessage();
		public MasterSettingController(IHostingEnvironment env, IConfiguration configuration)
		{
			_env = env;
			Configuration = configuration;
		}


		// GET: api/MasterSetting
		[HttpGet]
        public IEnumerable<string> Get()
        {
			
            return new string[] { "value1", "value2" };
        }


        // GET: api/MasterSetting/5
        [HttpGet("{id}", Name = "Get")]
        public string Get(int id)
        {
            return "value";
        }

		//* Equipment Detail Master Section *//

		[HttpGet("{Keyword}")]
		[ActionName("GetEQDetail")]
		public IEnumerable<Models.EQDetail> GetEQDetail(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			string userName = User.Identity.Name;
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetEQDetail(Keyword, connectionString, userName);
			return data;

		}

		[HttpGet("{id}")]
		[ActionName("GetEQDetails")]
		public IEnumerable<Models.EQList> GetEQDetails(string id)
		{

			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetEQDetails(id, connectionString);
			return data;

		}

		[HttpPost]
		[ActionName("InsertEQDetail")]
		public int InsertEQDetail([FromBody]EQDetail eQDetail)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertEQDetail(eQDetail, User.Identity.Name, connectionString);
			return data;
		}

		[HttpPost]
		[ActionName("UpdateEQDetail")]
		public int UpdateEQDetail([FromBody]EQDetail eQDetail)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateEQDetail(eQDetail, User.Identity.Name, connectionString);
			return data;
		}

		[HttpDelete("{id}")]
		[ActionName("DeleteEQDetail")]
		public HttpResponseMessage DeleteEQDetail(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteEQDetail(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK,'1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}
		//***************************************************Equipment List Section************************************************************//
		[HttpGet("{EQDetailId}/{LocationId}/{Keyword}")]
		[ActionName("GetEQList")]
		public IEnumerable<Models.EQList> GetEQList(int EQDetailId,  int LocationId, string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetEQList(Keyword, EQDetailId, LocationId, connectionString);
			return data;

		}


		[HttpGet("{Keyword}")]
		[ActionName("GetEQListDetail")]
		public IEnumerable<Models.Part> GetEQListDetail(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetEQListDetail(Keyword, connectionString);
			return data;

		}

		[HttpGet]
		[ActionName("GetEQListTotalWeight")]
		public IEnumerable<Models.EQListTotalWeight> GetEQListTotalWeight()
		{
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetEQListTotalWeight(connectionString);
			return data;

		}

		[HttpPost]
		[ActionName("InsertEQList")]
		public int InsertEQList([FromBody]EQList EQList)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertEQList(EQList, User.Identity.Name, connectionString);
			return data;
		}

		#region UploadFiles
		[HttpPost, ActionName("UploadEqList")]
		public async Task<HttpResponseMessage> UploadEqList()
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

				//{  
				// save the file to the database  
				//}  

				try
				{
					string connectionString = Configuration.GetConnectionString("DefaultConnection");
					using (SqlConnection conn = new SqlConnection(connectionString))
					{
						conn.Open();
						if (provider.FormData["Id"] == "0")
						{
							DynamicParameters param = new DynamicParameters(new { tagNumber = provider.FormData["TagNumber"], location = provider.FormData["Location"], subLocation = provider.FormData["SubLocation"], eqNumber = provider.FormData["EqNumber"], isUniques = provider.FormData["IsUnique"], eqDetailId = provider.FormData["EqDetailId"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userId = User.Identity.Name });

							var result = conn.Execute("AddEQList", param, commandType: CommandType.StoredProcedure);
					
						}
						else {
							DynamicParameters param = new DynamicParameters(new { eqListId = provider.FormData["Id"], tagNumber = provider.FormData["TagNumber"], locationId = provider.FormData["Location"], subLocation = provider.FormData["SubLocation"], equipmentNumber = provider.FormData["EqNumber"], isUniques = provider.FormData["IsUnique"], eqDetailId = provider.FormData["EqDetailId"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userId = User.Identity.Name });

							var result = conn.Execute("UpdateEQList", param, commandType: CommandType.StoredProcedure);

						}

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


		[HttpPost]
		[ActionName("UpdateEQList")]
		public int UpdateEQList([FromBody]EQList EQList)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateEQList(EQList, User.Identity.Name, connectionString);
			return data;
		}

		[HttpDelete("{id}")]
		[ActionName("DeleteEQList")]
		public HttpResponseMessage DeleteEQList(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteEQList(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}
		//*================================ Part Master Section ===================================*//

		[HttpGet("{EQDetailId}/{LocationId}/{Keyword}")]
		[ActionName("GetPart")]
		public IEnumerable<Models.Part> GetPart(int EQDetailId, int LocationId, string Keyword)
		{
			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetPart(EQDetailId, LocationId, Keyword, connectionString);
			return data;

		}


		[HttpDelete("{id}")]
		[ActionName("DeleteEQPart")]
		public HttpResponseMessage DeleteEQPart(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteEQPart(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}
		[HttpPost]
		[ActionName("InsertPart")]
		public HttpResponseMessage InsertPart([FromBody]Part part)
		{

			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertPart(part, User.Identity.Name, connectionString);
			switch (data.Item1)
				{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, "Success Add New Part, " + data.Item3 + " current Total Weight: " + data.Item2);
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Total weight for " + data.Item3 + " is more than 100, current Total Weight: " + data.Item2);
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
				}
			}

		[HttpPost]
		[ActionName("UpdatePart")]
		public HttpResponseMessage UpdatePart([FromBody] Part part)
		{

			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdatePart(part, User.Identity.Name, connectionString);
			switch (data.Item1)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, "Success Update Part, " + data.Item3 + " current Total Weight: " + data.Item2);
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Total weight for " + data.Item3 + " is more than 100, current Total Weight: " + data.Item2);
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

		//* Part Master Section *//

		// PUT: api/MasterSetting/5
		[HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}

        [HttpGet("{Keyword}")]
        [ActionName("GetCategory")]
        public IEnumerable<Models.Category> GetCategory(string Keyword)
        {

            if (Keyword == "null")
            {
                Keyword = "";
            }
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            string userName = User.Identity.Name;
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetCategory(Keyword, connectionString);
            return data;

        }

        //************************************LOCATION MASTER SECTION******************************\\


        [HttpGet("{Keyword}")]
		[ActionName("GetLocation")]
		public IEnumerable<Models.Location> GetLocation(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
            string userName = User.Identity.Name;
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetLocation(Keyword, connectionString, userName);
			return data;

		}

		[HttpDelete("{id}")]
		[ActionName("DeleteLocation")]
		public HttpResponseMessage DeleteLocation(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteLocation(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Data Not Found");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

		[HttpPost]
		[ActionName("InsertLocation")]
		public int InsertLocation([FromBody]Location locations)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertLocation(locations, User.Identity.Name, connectionString);
			return data;
		}


		[HttpPost]
		[ActionName("UpdateLocation")]
		public int UpdateLocation([FromBody]Location Location)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateLocation(Location, User.Identity.Name, connectionString);
			switch (data)
			{
				case 0:
					return 0;
				case 1:
					return 500;
				default:
					return 404;
			}
			
		}

		//***************************************************Master Misc************************************************************//
		[HttpGet("{Keyword}")]
		[ActionName("eqDetailLookup")]
		public IEnumerable<Models.EQDetail> EQDetailLookup(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            string userName = User.Identity.Name;
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.EQDetailLookup(Keyword, connectionString, userName);
			return data;

		}

		[HttpGet("{Keyword}")]
		[ActionName("eQListLookUp")]
		public IEnumerable<Models.EQList> EQListLookUp(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.EQListLookup(Keyword, connectionString);
			return data;

		}

		[HttpGet("{Keyword}")]
		[ActionName("SCEDetailLookup")]
		public IEnumerable<Models.SCEDetail> SCEDetailLookup(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			string userName = User.Identity.Name;
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.SCEDetailLookup(Keyword, connectionString, userName);
			return data;

		}

		[HttpGet("{Keyword}")]
		[ActionName("SCEListLookUp")]
		public IEnumerable<Models.SCEList> SCEListLookUp(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.SCEListLookup(Keyword, connectionString);
			return data;

		}

		#region HumanReadinessLevel
		[HttpGet]
        [ActionName("GetHumanReadinessLevel")]
        public HttpResponseMessage GetHumanReadinessLevel()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    //DynamicParameters param = new DynamicParameters(new { tagNumber = eQList.TagNumber, eqNumber = eQList.EquipmentNumber, location = eQList.NewLocationId, isUniques = eQList.isUnique, eqDetailId = eQList.NewEQDetailId, userId = 1 });
                    var result = connection.Query<HumanReadinessLevel>("dbo.GetHumanReadinessLevel", commandType: CommandType.StoredProcedure);

                    connection.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, result);

                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
                }

            }

        }

        [HttpPost]
        [ActionName("UpdateHumanReadinessLevel")]
        public HttpResponseMessage UpdateHumanReadinessLevel(HumanReadinessLevel data)
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { Id = data.Id, Threshold = data.Threshold });
                    var result = connection.Execute("dbo.UpdateHumanReadinessLevel", param,  commandType: CommandType.StoredProcedure);

                    connection.Close();
                    return Request.CreateResponse(HttpStatusCode.OK, result);

                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
                }

            }

        }

		#endregion

		//* SCE Detail Master Section *//

		[HttpGet("{Keyword}")]
		[ActionName("GetSCEDetail")]
		public IEnumerable<Models.SCEDetail> GetSCEDetail(string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"]; 
			string userName = User.Identity.Name;
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEDetail(userName, Keyword,connectionString);
			return data;

		}

        [HttpGet("{id}")]
        [ActionName("GetSCEDetails")]
        public IEnumerable<Models.SCEList> GetSCEDetails(string id)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEDetails(id, connectionString);
            return data;

        }

        [HttpPost]
		[ActionName("InsertSCEDetail")]
		public int InsertSCEDetail([FromBody] SCEDetail sceDetail)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertSCEDetail(sceDetail, User.Identity.Name, connectionString);
			return data;
		}

		[HttpPost]
		[ActionName("UpdateSCEDetail")]
		public int UpdateSCEDetail([FromBody] SCEDetail sceDetail)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateSCEDetail(sceDetail, User.Identity.Name, connectionString);
			return data;
		}

		[HttpDelete("{id}")]
		[ActionName("DeleteSCEDetail")]
		public HttpResponseMessage DeleteSCEDetail(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteSCEDetail(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

		// ------------------------------------ End SCE Detail -----------------------------------------------------------------------

		//***************************************************SCE List Section************************************************************//
		[HttpGet("{SCEDetailId}/{LocationId}/{Keyword}")]
		[ActionName("GetSCEList")]
		public IEnumerable<Models.SCEList> GetSCEList(int SCEDetailId, int LocationId, string Keyword)
		{

			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEList(Keyword, SCEDetailId, LocationId, connectionString);
			return data;

		}


        [HttpGet("{Keyword}")]
        [ActionName("GetSCEListDetail")]
        public IEnumerable<Models.SCEPart> GetSCEListDetail(string Keyword)
        {

            if (Keyword == "null")
            {
                Keyword = "";
            }
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEListDetail(Keyword, connectionString);
            return data;

        }

        [HttpGet]
        [ActionName("GetSCEListTotalWeight")]
        public IEnumerable<Models.SCEListTotalWeight> GetSCEListTotalWeight()
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEListTotalWeight(connectionString);
            return data;

        }

        [HttpPost]
		[ActionName("InsertSCEList")]
		public int InsertSCEList([FromBody] SCEList SCEList)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertSCEList(SCEList, User.Identity.Name, connectionString);
			return data;
		}

		#region UploadFiles
		[HttpPost, ActionName("UploadSCEList")]
		public async Task<HttpResponseMessage> UploadSCEList()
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

				//{  
				// save the file to the database  
				//}  

				try
				{
					string connectionString = Configuration.GetConnectionString("DefaultConnection");
					using (SqlConnection conn = new SqlConnection(connectionString))
					{
						conn.Open();
						if (provider.FormData["Id"] == "0")
						{
							DynamicParameters param = new DynamicParameters(new { tagNumber = provider.FormData["TagNumber"], location = provider.FormData["Location"], subLocation = provider.FormData["SubLocation"], SCENumber = provider.FormData["SCENumber"], isUniques = provider.FormData["IsUnique"], SCEDetailId = provider.FormData["SCEDetailId"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userId = User.Identity.Name });

							var result = conn.Execute("AddSCEList", param, commandType: CommandType.StoredProcedure);

						}
						else
						{
							DynamicParameters param = new DynamicParameters(new { SCEListId = provider.FormData["Id"], tagNumber = provider.FormData["TagNumber"], locationId = provider.FormData["Location"], subLocation = provider.FormData["SubLocation"], SCENumber = provider.FormData["SCENumber"], isUniques = provider.FormData["IsUnique"], SCEDetailId = provider.FormData["SCEDetailId"], fileName, contentType, fileSize = fileSizeKB, data = fileBytes, userId = User.Identity.Name });

							var result = conn.Execute("UpdateSCEList", param, commandType: CommandType.StoredProcedure);

						}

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


		[HttpPost]
		[ActionName("UpdateSCEList")]
		public int UpdateSCEList([FromBody] SCEList SCEList)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateSCEList(SCEList, User.Identity.Name, connectionString);
			return data;
		}

		[HttpDelete("{id}")]
		[ActionName("DeleteSCEList")]
		public HttpResponseMessage DeleteSCEList(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeleteSCEList(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

		// ------------------------------------ End SCE List -----------------------------------------------------------------------

		//*================================ Part Master Section ===================================*//

		[HttpGet("{EQDetailId}/{LocationId}/{Keyword}")]
		[ActionName("GetSCEPart")]
		public IEnumerable<Models.SCEPart> GetSCEPart(int EQDetailId, int LocationId, string Keyword)
		{
			if (Keyword == "null")
			{
				Keyword = "";
			}
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetSCEPart(EQDetailId, LocationId, Keyword, connectionString);
			return data;

		}


		[HttpDelete("{id}")]
		[ActionName("DeletePart")]
		public HttpResponseMessage DeletePart(int id)
		{
			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.DeletePart(id, connectionString);
			switch (data)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, '1');
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Please delete related data first");
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}
		[HttpPost]
		[ActionName("InsertSCEPart")]
		public HttpResponseMessage InsertSCEPart([FromBody] SCEPart part)
		{

			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.InsertSCEPart(part, User.Identity.Name, connectionString);
			switch (data.Item1)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, "Success Add New Part, " + data.Item3 + " current Total Weight: " + data.Item2);
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Total weight for " + data.Item3 + " is more than 100, current Total Weight: " + data.Item2);
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

		[HttpPost]
		[ActionName("UpdateSCEPart")]
		public HttpResponseMessage UpdateSCEPart([FromBody] SCEPart partSCE)
		{

			string connectionString = Configuration.GetConnectionString("DefaultConnection");
			var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateSCEPart(partSCE, User.Identity.Name, connectionString);
			switch (data.Item1)
			{
				case 0:
					return Request.CreateResponse(HttpStatusCode.OK, "Success Update Part, " + data.Item3 + " current Total Weight: " + data.Item2);
				case 1:
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Total weight for " + data.Item3 + " is more than 100, current Total Weight: " + data.Item2);
				default:
					return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
			}
		}

        //* Part Master Section *//

        [HttpGet]
        [ActionName("GetUserCategory")]
        public IEnumerable<Models.Category> GetUserCategory()
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetUserCategory(connectionString);
            return data;

        }

        [HttpGet("{CategoryId}")]
        [ActionName("GetUserCategoryNonMember")]
        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserCategoryNonMember(int categoryId)
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetUserCategoryNonMember(categoryId, connectionString);
            return data;

        }


        [ActionName("GetUserProfile")]
        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserProfile()
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
			string userName = User.Identity.Name;
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetUserProfile(userName, connectionString);
            return data;

        }

        [HttpGet("{CategoryId}")]
        [ActionName("GetUserCategoryMember")]
        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserCategoryMember(int categoryId)
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.GetUserCategoryMember(categoryId, connectionString);
            return data;

        }

        [HttpPost("{CategoryId}/{UserId}")]
        [ActionName("UpdateUserCategory")]
        public IEnumerable<Models.CategoryUserMemberNonMember> UpdateUserCategory(string userId, int categoryId)
        {
            string connectionString = Configuration["ConnectionStrings:DefaultConnection"];
            var data = DataAccess.DbContext<DataAccess.MasterSetting>.Instance.Entity.UpdateUserCategory(userId, categoryId, connectionString);
            return data;

        }
    }
}
