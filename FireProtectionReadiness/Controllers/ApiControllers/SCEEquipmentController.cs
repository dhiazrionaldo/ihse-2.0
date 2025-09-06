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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FireProtectionReadiness.Controllers.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class SCEEquipmentController : ApiController
    {
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public SCEEquipmentController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }
        
        [HttpGet]
        public HttpResponseMessage GetSCEEquipmentLatestAndList()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentLatestAndList(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, ex.Message);
            }
        }

        [HttpGet]
        public HttpResponseMessage GetSCEList()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEList(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, ex.Message);
            }
        }

        [HttpGet("{SCEName}")]
        [ActionName("GetSCEListByNameForDropdown")]
        public HttpResponseMessage GetSCEListByNameForDropdown(string SCEName)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEListByNameForDropdown(SCEName, userName,connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);

                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetSCEEquipmentChart")]
        public HttpResponseMessage GetSCEEquipmentChart()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentChart(connectionString, userName);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{SCEListId}")]
        [ActionName("GetSCEEquipmentByEquipmentListId")]
        public HttpResponseMessage GetSCEEquipmentByEquipmentListId(string SCEListId)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentByEquipmentListId(connectionString, SCEListId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{tagNumber}")]
        [ActionName("GetSafetyCriticalEquipmentParts")]
        public HttpResponseMessage GetSCEEquipmentParts(string tagNumber)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters(new { tagNumber = tagNumber });
                    var result = conn.QueryMultiple("GetSCEPartBySCEListCode", param, commandType: CommandType.StoredProcedure);
                    var eqDesc = result.Read<Models.SafetyCriticalEquipmentDetail>().FirstOrDefault();
                    var parts = result.Read<Models.SCEInspectionTable>();
                    conn.Close();

                    return Request.CreateResponse(HttpStatusCode.OK, Tuple.Create(eqDesc, parts));
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetChartSCE")]
        public HttpResponseMessage GetChartSCE() {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetChartSCE(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [HttpGet]
        [ActionName("GetChartSCEMobile")]
        public HttpResponseMessage GetChartSCEMobile()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetChartSCEMobile(connectionString, userName);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{CategoryId}")]
		[ActionName("GetTotalInfoSCE")]
        public HttpResponseMessage GetTotalInfoSCE(int categoryId)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetTotalInfoSCE(connectionString, userName, categoryId);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{CategoryId}")]
        [ActionName("GetTotalInfoSCEMobile")]
        public HttpResponseMessage GetTotalInfoSCEMobile(int categoryId)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetTotalInfoSCEMobile(connectionString, userName, categoryId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetLatestInfoSCE")]
        public HttpResponseMessage GetLatestInfoSCE()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetLatestInfoSCE(connectionString);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpPost]
        [ActionName("SaveSCEInspectionParts")]
        public HttpResponseMessage SaveSCEInspectionParts([FromBody] Models.SafetyCriticalEquipmentDetail equipmentDetail)
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.SaveSCEInspectionParts(connectionString, equipmentDetail, userName);

                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (Exception ex)
                {                    
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ActionName("DeleteSCEInspectionScore")]
        public HttpResponseMessage DeleteSCEInspectionScore(int id)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.DeleteSCEInspectionScore(connectionString, id);

                switch (result)
                {
                    case 0:
                        return Request.CreateResponse(HttpStatusCode.OK, '1');
                    case 1:
                        return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Missing EQ List ID");
                    default:
                        return Request.CreateErrorResponse(HttpStatusCode.Conflict, "Error unexpected");
                }
                
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


		[HttpGet("{tagNumber}")]
        [ActionName("GetSCEEquipmentDetailHistory")]
        public IEnumerable<Models.SCEDetailHistory> GetSCEEquipmentDetailHistory(string tagNumber)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentDetailHistory(connectionString, tagNumber);
                return result;                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("{id}/{tagNumber}")]
        [ActionName("GetSCEEquipmentPartHistory")]
        public IEnumerable<Models.SCEPartHistory> GetFireEquipmentPartHistory(int id, string tagNumber)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentPartHistory(connectionString, id, tagNumber);
                return result;            
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

		[HttpGet("{SCECode}")]
		[ActionName("GetSCEEquipmentPrintData")]
		public HttpResponseMessage GetSCEEquipmentPrintData(string SCECode)
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.SCEquipment>.Instance.Entity.GetSCEEquipmentPrintData(connectionString, SCECode);
					return Request.CreateResponse(HttpStatusCode.OK, result);
				}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
			}
		}
	}
}
