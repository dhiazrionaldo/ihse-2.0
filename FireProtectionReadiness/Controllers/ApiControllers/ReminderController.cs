using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Fire_Protection_Readiness.Models;
using Microsoft.AspNetCore.Identity;

namespace FireProtectionReadiness.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/Reminder/[action]")]
    public class ReminderController : System.Web.Http.ApiController
    {
     
        // Get Config
        public IConfiguration Configuration { get; }
        private IHostingEnvironment _env;
        HttpResponseMessage response = new HttpResponseMessage();
        public ReminderController(IHostingEnvironment env, IConfiguration configuration)
        {
            _env = env;
            Configuration = configuration;
        }

        [HttpGet]
        [ActionName("GetAllReminder")]
        public HttpResponseMessage Get()
        {
            
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetAllReminder(connectionString);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet("{EQDetailId}")]
        [ActionName("GetDailyReminder")]
        public HttpResponseMessage GetDailyReminder(int EQDetailId)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetDailyReminder(connectionString, EQDetailId, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet("{EQDetailId}")]
        [ActionName("GetWeeklyReminder")]
        public HttpResponseMessage GetWeeklyReminder(int EQDetailId)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetWeeklyReminder(connectionString, EQDetailId, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet("{EQDetailId}")]
        [ActionName("GetMonthlyReminder")]
        public HttpResponseMessage GetMonthlyReminder(int EQDetailId)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetMonthlyReminder(connectionString, EQDetailId, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet("{EQDetailId}")]
        [ActionName("GetYearlyReminder")]
        public HttpResponseMessage GetYearlyReminder(int EQDetailId)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetYearlyReminder(connectionString, EQDetailId, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetDailyReminderNotification")]
        public HttpResponseMessage GetDailyReminderNotification()
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetDailyNotification(connectionString, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetWeeklyReminderNotification")]
        public HttpResponseMessage GetWeeklyReminderNotification()
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetWeeklyNotification(connectionString, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetMonthlyReminderNotification")]
        public HttpResponseMessage GetMonthlyReminderNotification()
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetMonthlyNotification(connectionString, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetYearlyReminderNotification")]
        public HttpResponseMessage GetYearlyReminderNotification()
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    string userName = User.Identity.Name;
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetYearlyNotification(connectionString, userName);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetTotalReminder")]
        public HttpResponseMessage GetTotalReminder(string q)
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetTotalReminder(connectionString, q);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpGet]
        [ActionName("GetReminderNotification")]
        public HttpResponseMessage GetReminderNotification()
        {

            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
                    {
                if (connectionString != null)
                {
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.GetReminderNotification(connectionString);
                    return this.Request.CreateResponse(HttpStatusCode.OK, data);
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
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, sqlEx.Message + "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
                }
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                return this.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "An error occurred, please try again or contact the administrator. " + ex.Message);
            }
        }

        [HttpPost]
        [ActionName("UpdateReminder")]
        public HttpResponseMessage Post([FromBody]Models.Reminder value)
        {


            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {                 
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.UpdateReminder(value, connectionString);
                        return this.Request.CreateResponse(HttpStatusCode.OK, "Success");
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

        [HttpPost]
        [ActionName("DeleteReminder")]
        public HttpResponseMessage DeleteReminder([FromBody] Models.Reminder value)
        {
            int idReminder = value.IdReminder;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.DeleteReminder(connectionString, idReminder);
                        return this.Request.CreateResponse(HttpStatusCode.OK, "Success");
                    }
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

        [HttpPut]
        public HttpResponseMessage CreateReminder([FromBody]Models.Reminder value)
        {
            string currentUserId = User.Identity.Name;
            string connectionString = Configuration.GetConnectionString("DefaultConnection");
            try
            {
                if (connectionString != null)
                {                  
                    var data = DataAccess.DbContext<DataAccess.Reminders>.Instance.Entity.CreateReminder(value, connectionString, currentUserId);
                        return this.Request.CreateResponse(HttpStatusCode.OK, "Success");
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