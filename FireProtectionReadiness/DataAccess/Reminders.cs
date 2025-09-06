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
    public class Reminders
    {
        public IEnumerable<Models.Reminder> GetAllReminder(string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var result = connection.Query<Models.Reminder>("dbo.GetReminders", commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetDailyReminder(string connectionString, int eqDetailId, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
				DynamicParameters param = new DynamicParameters(new { eqDetailId = eqDetailId, userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderDaily", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetWeeklyReminder(string connectionString, int eqDetailId, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { eqDetailId = eqDetailId, userName = userName});
                var result = connection.Query<Models.Part>("dbo.GetReminderWeekly", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetMonthlyReminder(string connectionString, int eqDetailId, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { eqDetailId = eqDetailId, userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderMonthly", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetYearlyReminder(string connectionString, int eqDetailId, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { eqDetailId = eqDetailId, userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderYearly", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetDailyNotification(string connectionString, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderNotificationDaily", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetWeeklyNotification(string connectionString, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderNotificationWeekly", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetMonthlyNotification(string connectionString, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderNotificationMonthly",  param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.Part> GetYearlyNotification(string connectionString, string userName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { userName = userName });
                var result = connection.Query<Models.Part>("dbo.GetReminderNotificationYearly", param, commandType: CommandType.StoredProcedure).ToList();
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.TotalReminder> GetTotalReminder(string connectionString, string q)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DynamicParameters param = new DynamicParameters(new { keyword = q });
                var result = connection.Query<Models.TotalReminder>("dbo.GetTotalReminders", param, commandType: CommandType.StoredProcedure);
                connection.Close();
                return result;
            }
        }

        public IEnumerable<Models.ReminderNotifications> GetReminderNotification(string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var result = connection.Query<Models.ReminderNotifications>("dbo.GetReminderNotification", commandType: CommandType.StoredProcedure);
                connection.Close();
                return result;
            }
        }

        public int DeleteReminder(string connectionString, int idReminder)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var result = connection.Execute("dbo.DeleteReminders", new { IdReminder = idReminder }, commandType: CommandType.StoredProcedure);

                connection.Close();

                return result;
            }
        }

        public int UpdateReminder([FromBody] Models.Reminder value, string connectionString)
        {
            var title = value.Title;
            var description = value.Description;
            var duedate = value.DueDate;
            var idReminder = value.IdReminder;
            var idEquipmentDetail = value.IdEquipmentDetail;
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var result = connection.Execute("dbo.UpdateReminders", new { IdReminder = idReminder, IdEquipmentDetail = idEquipmentDetail, Title = title, Description = description, DueDate = duedate }, commandType: CommandType.StoredProcedure);

                connection.Close();

                return result;
            }
        }

        public int CreateReminder([FromBody] Models.Reminder value, string connectionString, string currentUserId)
        {
            var idEquipmentDetail = value.IdEquipmentDetail;
            var title = value.Title;
            var description = value.Description;
            var dueDate = value.DueDate;
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var result = connection.Execute("dbo.CreateReminders", new { IdEquipmentDetail = idEquipmentDetail, Title = title, Description = description, DueDate = dueDate, CreatedBy = currentUserId }, commandType: CommandType.StoredProcedure);

                connection.Close();

                return result;
            }
        }
    }
}