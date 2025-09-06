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
    [Route("api/Human/[action]")]
    public class HumanController : ApiController
    {
        //Get config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public HumanController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }

        [HttpGet]
        [ActionName("GetHumanReadiness")]
        public HttpResponseMessage GetHumanReadiness()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.Human>.Instance.Entity.GetHumanReadiness(connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [ActionName("GetChartHumanReadiness")]
        public HttpResponseMessage GetChartHumanReadiness()
        {
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.Human>.Instance.Entity.GetChartHumanReadiness(connectionString);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
		[ActionName("UpdateHumanReadiness")]
        public HttpResponseMessage UpdateHumanReadiness([FromBody] HumanReadiness human)
		{
            string userName = User.Identity.Name;
				string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.Human>.Instance.Entity.UpdateHumanReadiness(human, connectionString, userName);
					return Request.CreateResponse(HttpStatusCode.OK, "OK");
				}

        [HttpPost("{id}")]
        [ActionName("DeleteHumanReadiness")]
        public HttpResponseMessage DeleteHumanReadiness(int id)
        {
            string userName = User.Identity.Name;
                string connectionString = Configuration.GetConnectionString("DefaultConnection");
            var data = DataAccess.DbContext<DataAccess.Human>.Instance.Entity.DeleteHuman(connectionString, id);
                    return Request.CreateResponse(HttpStatusCode.OK, "OK");
                }
            }
}