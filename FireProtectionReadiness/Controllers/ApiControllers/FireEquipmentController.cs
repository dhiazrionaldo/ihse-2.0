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
    public class FireEquipmentController : ApiController
    {
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public FireEquipmentController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }
        
        [HttpGet]
        public HttpResponseMessage GetFireEquipmentLatestAndList()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentLatestAndList(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, ex.Message);
            }
        }

        [HttpGet]
        public HttpResponseMessage GetEquipmentList()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetEquipmentList(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden, ex.Message);
            }
        }

        [HttpGet("{equipmentName}")]
        [ActionName("GetEquipmentListByNameForDropdown")]
        public HttpResponseMessage GetEquipmentListByNameForDropdown(string equipmentName)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetEquipmentListByNameForDropdown(equipmentName, userName, connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);

                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{equipmentName}")]
        [ActionName("GetNotReadyEquipmentListByName")]
        public HttpResponseMessage GetNotReadyEquipmentListByName(string equipmentName)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetNotReadyEquipmentListByName(equipmentName, connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetFireEquipmentChart")]
        public HttpResponseMessage GetFireEquipmentChart()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentChart(connectionString, userName);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch(Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{equipmentListId}")]
        [ActionName("GetFireEquipmentByEquipmentListId")]
        public HttpResponseMessage GetFireEquipmentByEquipmentListId(string equipmentListId)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentByEquipmentListId(connectionString, equipmentListId);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet("{tagNumber}/{inspection}")]
        [ActionName("GetFireEquipmentParts")]
        public HttpResponseMessage GetFireEquipmentParts(string tagNumber, string inspection)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DynamicParameters param = new DynamicParameters(new { tagNumber = tagNumber, inspection = inspection });
                    var result = conn.QueryMultiple("GetEQPartByEQListCode", param, commandType: CommandType.StoredProcedure);
                    var eqDesc = result.Read<Models.EquipmentDetail>().FirstOrDefault();
                    var parts = result.Read<Models.InspectionEquipmentTable>();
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
        [ActionName("GetChartEquipment")]
        public HttpResponseMessage GetChartEquipment() {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetChartEquipment(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, data);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetChartEquipmentMobile")]
        public HttpResponseMessage GetChartEquipmentMobile()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var data = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetChartEquipmentMobile(connectionString, userName);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetTotalInfoEquipment")]
        public HttpResponseMessage GetTotalInfoEquipment()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                string userName = User.Identity.Name;
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetTotalInfoEquipment(connectionString, userName);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

		[HttpGet("{CategoryId}")]
		[ActionName("GetTotalInfoEquipmentFilter")]
		public HttpResponseMessage GetTotalInfoEquipmentFilter(int categoryId)
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
				string userName = User.Identity.Name;
				var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetTotalInfoEquipmentFilter(categoryId, connectionString);
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
			}
		}

		[HttpGet]
        [ActionName("GetTotalInfoEquipmentValidation")]
        public HttpResponseMessage GetTotalInfoEquipmentValidation()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetTotalInfoEquipmentValidation(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetLatestInfoEquipment")]
        public HttpResponseMessage GetLatestInfoEquipment()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetLatestInfoEquipment(connectionString);
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpPost]
        [ActionName("SaveInspectionParts")]
        public HttpResponseMessage SaveInspectionParts([FromBody] Models.EquipmentDetail equipmentDetail)
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.SaveInspectionParts(connectionString, equipmentDetail, userName);

                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (Exception ex)
                {                    
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpPost]
        [ActionName("Validate")]
        public HttpResponseMessage Validate()
        {
            try
            {
                string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.Validate(connectionString, userName);

                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ActionName("DeleteInspectionScore")]
        public HttpResponseMessage DeleteInspectionScore(int id)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.DeleteInspectionScore(connectionString, id);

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
        [ActionName("GetFireEquipmentDetailHistory")]
        public IEnumerable<Models.EquipmentDetailHistory> GetFireEquipmentDetailHistory(string tagNumber)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentDetailHistory(connectionString, tagNumber);
                return result;                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("{id}/{tagNumber}")]
        [ActionName("GetFireEquipmentPartHistory")]
        public IEnumerable<Models.EquipmentPartHistory> GetFireEquipmentPartHistory(int id, string tagNumber)
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentPartHistory(connectionString, id, tagNumber);
                return result;            
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

		[HttpGet("{equipmentCode}")]
		[ActionName("GetFireEquipmentPrintData")]
		public HttpResponseMessage GetFireEquipmentPrintData(string equipmentCode)
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetFireEquipmentPrintData(connectionString, equipmentCode);
					return Request.CreateResponse(HttpStatusCode.OK, result);
				}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
			}
		}

		[ActionName("GetSummaryIncident")]
		public HttpResponseMessage GetSummaryIncident()
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
				var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetIncidentSummary(connectionString);
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
			}
		}

		[ActionName("GetEquipmentDamageSummary")]
		public HttpResponseMessage GetEquipmentDamageSummary()
		{
			try
			{
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
				var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetEquipmentDamageSummary(connectionString);
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
			}
		}

        [ActionName("GetUnsafeActConditionSummary")]
        public HttpResponseMessage GetUnsafeActConditionSummary()
        {
            try
            {
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
                var result = DataAccess.DbContext<DataAccess.FireEquipment>.Instance.Entity.GetUnsafeActConditionSummary(connectionString);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
    }
}
