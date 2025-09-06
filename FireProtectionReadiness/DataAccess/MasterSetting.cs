using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using FireProtectionReadiness.Models;
using Dapper;
using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Fire_Protection_Readiness.Models;

namespace FireProtectionReadiness.DataAccess
{
	public class MasterSetting
	{		
		
        public IEnumerable<Models.User> GetUser(int pageIndex, int pageSize, string q, int rowCounts, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, pageIndex = 0, pageSize = 10, rowCount = 0 });
					var result = connection.Query<Models.User>("GetUser", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

        //**Equipment Detail Section**//
        public IEnumerable<Models.EQDetail> GetEQDetail(string q, string connectionString, string userName)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0, userName = userName });
					var result = connection.Query<Models.EQDetail>("GetEQDetail", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}


		public IEnumerable<Models.EQList> GetEQDetails(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { eQDetailId = q});
					var result = connection.Query<Models.EQList>("GetEQDetailDetail", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public int InsertEQDetail([FromBody]EQDetail eQDetail, string username, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { equipmentCode = eQDetail.NewEquipmentCode, equipmentName = eQDetail.NewEquipmentName, weight = eQDetail.NewWeight, categoryId = eQDetail.NewCategoryId, terminalId = eQDetail.NewTerminalId, userId = username});
					var result = connection.Query<EQDetail>("AddEQDetail", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int UpdateEQDetail([FromBody]EQDetail eQDetail, string username, string connectionString)
		{

			int returnValue = 99;
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					
					connection.Open();
					var param = new DynamicParameters(new { eqDetailId = eQDetail.Id, categoryId = eQDetail.NewCategoryId, weight = eQDetail.NewWeight, userId = username });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					var result = connection.Query<EQDetail>("UpdateEQDetail", param, commandType: CommandType.StoredProcedure);
					connection.Execute("UpdateEQDetail", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return returnValue;
				}


			}

		}

		public int DeleteEQDetail(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { eQDetailId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteEQDetail", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}
		//***************************************************Equipment List Section************************************************************//
		public IEnumerable<Models.EQList> GetEQList(string q, int eqDetailId, int locationId, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, eqDetailId = eqDetailId, locationId = locationId });
					var result = connection.Query<Models.EQList>("GetEQList", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}
		}

		public IEnumerable<Models.Part> GetEQListDetail(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { eqListId = q});
					var result = connection.Query<Models.Part>("GetEQListDetail", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.EQListTotalWeight> GetEQListTotalWeight(string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					var result = connection.Query<Models.EQListTotalWeight>("GetEQListTotalWeight", commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

			}
				catch (Exception e)
				{
					return null;
				}

		}
		}

		public int InsertEQList([FromBody]EQList eqList, string user, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { tagNumber = eqList.TagNumber, location = eqList.LocationId, subLocation = eqList.SubLocation, eqNumber = eqList.EquipmentNumber, isUniques = eqList.isUnique, eqDetailId = eqList.EQDetailId, fileName = "", contentType = "", fileSize = 0, data = 0,  terminalId = eqList.TerminalId, userId = user });
					var result = connection.Query<EQDetail>("AddEQList", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int UpdateEQList([FromBody]EQList eqList, string user, string connectionString)
		{
			
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { eqListId = eqList.Id, tagNumber = eqList.TagNumber, locationId = eqList.LocationId, subLocation = eqList.SubLocation, equipmentNumber = eqList.EquipmentNumber, isUniques = eqList.isUnique, eqDetailId = eqList.EQDetailId, fileName = "", contentType = "", fileSize = 0, data = 0, userId = user });
					var result = connection.Query<EQDetail>("UpdateEQList", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int DeleteEQList(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { eQListId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteEQList", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		//**Equipment Part Section**//

		public IEnumerable<Models.Part> GetPart(int eqDetailId, int locationId, string q, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, eqDetailId = eqDetailId, locationId = locationId });
					var result = connection.Query<Models.Part>("GetEQPart", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}
			}
		}

		public Tuple<int, int, string> InsertPart(Part part, string user, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue, totalWeight;
					connection.Open();
					var param = new DynamicParameters(new { partName = part.PartName, weight = part.Weight, eQListCode = part.TagNumber, isCount = part.IsCount, isCritical = part.IsCritical, terminalId = part.TerminalId, userId = user, isDaily = part.IsDaily, isWeekly = part.IsWeekly, isMonthly = part.IsMonthly, isYearly = part.IsYearly });
					param.Add("@totalWeight", "", DbType.Int32, ParameterDirection.Output);
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("AddEQPart", param, commandType: CommandType.StoredProcedure);
					totalWeight = param.Get<int>("@totalWeight");
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return Tuple.Create(returnValue, totalWeight, part.TagNumber);

				}
				catch (Exception e)
				{
					return Tuple.Create(99, 0, part.TagNumber);
				}
			}
			}

		public Tuple<int, int, string> UpdatePart(Part part, string user, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue, totalWeight;
					connection.Open();
					var param = new DynamicParameters(new { eQPartId = part.Id, partName = part.PartName, weight = part.Weight, eQListCode = part.TagNumber, isCount = part.IsCount, isCritical = part.IsCritical, userId = user, isDaily = part.IsDaily, isWeekly = part.IsWeekly, isMonthly = part.IsMonthly, isYearly = part.IsYearly });
					param.Add("@totalWeight", "", DbType.Int32, ParameterDirection.Output);
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("UpdateEQPart", param, commandType: CommandType.StoredProcedure);
					totalWeight = param.Get<int>("@totalWeight");
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return Tuple.Create(returnValue, totalWeight, part.TagNumber);

				}
				catch (Exception e)
				{
					return Tuple.Create(99, 0, part.TagNumber);
				}
			}
		}

		public int DeleteEQPart(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { eQPartId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteEQPart", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}



		public IEnumerable<Models.Role> GetRoles(string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					
					var result = connection.Query<Models.Role>("GetRole", commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.Category> GetCategory(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0 });
					var result = connection.Query<Models.Category>("GetCategory", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		//**Location Section**//

		public IEnumerable<Models.Location> GetLocation(string q, string connectionString, string userName)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0, userName = userName });
					var result = connection.Query<Models.Location>("GetLocation", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public int DeleteLocation(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { locationId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteLocation", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}


		public int InsertLocation([FromBody]Location location, string username, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { locationName = location.NewLocationName, locationCode = location.NewLocationCode, locationTypeId = location.NewLocationType, TerminalId = location.NewTerminalId, userId = username });
					var result = connection.Query<Location>("AddLocation", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int UpdateLocation([FromBody]Location Location, string username, string connectionString)
		{

			int returnValue = 99;
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{

					connection.Open();
					var param = new DynamicParameters(new { locationId = Location.Id, locationName = Location.LocationName, locationCode = Location.LocationCode, locationType = Location.LocationType, userId = username });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					//var result = connection.Query<EQDetail>("UpdateEQDetail", param, commandType: CommandType.StoredProcedure);
					connection.Execute("UpdateLocation", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return returnValue;
				}


			}

		}


		//***************************************************Misc************************************************************//
		public IEnumerable<Models.EQDetail> EQDetailLookup(string q, string connectionString, string userName)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0, userName = userName });
					var result = connection.Query<Models.EQDetail>("GetEQDetailForInputEQList", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.EQList> EQListLookup(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0 });
					var result = connection.Query<Models.EQList>("GetEQListLookUp", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.SCEDetail> SCEDetailLookup(string q, string connectionString, string userName)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0, userName = userName });
					var result = connection.Query<Models.SCEDetail>("GetSCEDetailForInputSCEList", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.SCEList> SCEListLookup(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, rowCount = 0 });
					var result = connection.Query<Models.SCEList>("GetSCEListLookUp", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		//**SCE Detail Section**//
		public IEnumerable<Models.SCEDetail> GetSCEDetail(string userName, string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { userName = userName, keyword = q, rowCount = 0 });
					var result = connection.Query<Models.SCEDetail>("GetSCEDetail", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}


        public IEnumerable<Models.SCEList> GetSCEDetails(string q, string connectionString)
        {


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { SCEDetailId = q });
                    var result = connection.Query<Models.SCEList>("GetSCEDetailDetail", param, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }

            }

        }

        public int InsertSCEDetail([FromBody] SCEDetail sceDetail, string username, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { sceCode = sceDetail.NewSCECode, sceName = sceDetail.NewSCEName, weight = sceDetail.NewWeight, categoryId = sceDetail.NewCategoryId, terminalId = sceDetail.NewTerminalId, userId = username });
					var result = connection.Query<SCEDetail>("AddSCEDetail", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int UpdateSCEDetail([FromBody] SCEDetail sceDetail, string username, string connectionString)
		{

			int returnValue = 99;
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{

					connection.Open();
					var param = new DynamicParameters(new { SCEDetailId = sceDetail.Id, categoryId = sceDetail.NewCategoryId, weight = sceDetail.NewWeight, userId = username });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					var result = connection.Query<SCEDetail>("UpdateSCEDetail", param, commandType: CommandType.StoredProcedure);
					connection.Execute("UpdateSCEDetail", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return returnValue;
				}


			}

		}

		public int DeleteSCEDetail(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { SCEDetailId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteSCEDetail", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}
		//----------------------- End SCE Detail Section --------------------------------------------------------------------------

		//***************************************************SCE List Section************************************************************//
		public IEnumerable<Models.SCEList> GetSCEList(string q, int SCEDetailId, int locationId, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, SCEDetailId = SCEDetailId, locationId = locationId });
					var result = connection.Query<Models.SCEList>("GetSCEList", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}
		}

		public IEnumerable<Models.SCEPart> GetSCEListDetail(string q, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { SCEListId = q });
					var result = connection.Query<Models.SCEPart>("GetSCEListDetail", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}

		}

		public IEnumerable<Models.SCEListTotalWeight> GetSCEListTotalWeight(string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					var result = connection.Query<Models.SCEListTotalWeight>("GetSCEListTotalWeight", commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}

			}
		}

		public int InsertSCEList([FromBody] SCEList SCEList, string user, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { tagNumber = SCEList.TagNumber, location = SCEList.LocationId, subLocation = SCEList.SubLocation, SCENumber = SCEList.SCENumber, isUniques = SCEList.isUnique, SCEDetailId = SCEList.SCEDetailId, fileName = "", contentType = "", fileSize = 0, data = 0, terminalId = SCEList.TerminalId, userId = user });
					var result = connection.Query<SCEDetail>("AddSCEList", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int UpdateSCEList([FromBody] SCEList SCEList, string user, string connectionString)
		{

			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { SCEListId = SCEList.Id, tagNumber = SCEList.TagNumber, locationId = SCEList.LocationId, subLocation = SCEList.SubLocation, SCENumber = SCEList.SCENumber, isUniques = SCEList.isUnique, SCEDetailId = SCEList.SCEDetailId, fileName = "", contentType = "", fileSize = 0, data = 0, userId = user });
					var result = connection.Query<SCEDetail>("UpdateSCEList", param, commandType: CommandType.StoredProcedure);

					connection.Close();
					return 0;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		public int DeleteSCEList(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { SCEListId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteSCEList", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

		//**SCE Part Section**//

		public IEnumerable<Models.SCEPart> GetSCEPart(int eqDetailId, int locationId, string q, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					connection.Open();
					DynamicParameters param = new DynamicParameters(new { keyword = q, SCEDetailId = eqDetailId, locationId = locationId });
					var result = connection.Query<Models.SCEPart>("GetSCEPart", param, commandType: CommandType.StoredProcedure);
					connection.Close();
					return result;

				}
				catch (Exception e)
				{
					return null;
				}
			}
		}

		public Tuple<int, int, string> InsertSCEPart(SCEPart part, string user, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue, totalWeight;
					connection.Open();
					var param = new DynamicParameters(new { SCEpartName = part.PartName, weight = part.Weight, SCEListCode = part.TagNumber, isCount = part.IsCount, isCritical = part.IsCritical, terminalId = part.TerminalId, userId = user });
					param.Add("@totalWeight", "", DbType.Int32, ParameterDirection.Output);
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("AddSCEPart", param, commandType: CommandType.StoredProcedure);
					totalWeight = param.Get<int>("@totalWeight");
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return Tuple.Create(returnValue, totalWeight, part.TagNumber);

				}
				catch (Exception e)
				{
					return Tuple.Create(99, 0, part.TagNumber);
				}
			}
		}

		public Tuple<int, int, string> UpdateSCEPart(SCEPart part, string user, string connectionString)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue, totalWeight;
					connection.Open();
					var param = new DynamicParameters(new { SCEPartId = part.Id, SCEpartName = part.PartName, weight = part.Weight, SCEListCode = part.TagNumber, isCount = part.IsCount, isCritical = part.IsCritical, userId = user });
					param.Add("@totalWeight", "", DbType.Int32, ParameterDirection.Output);
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("UpdateSCEPart", param, commandType: CommandType.StoredProcedure);
					totalWeight = param.Get<int>("@totalWeight");
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return Tuple.Create(returnValue, totalWeight, part.TagNumber);

				}
				catch (Exception e)
				{
					return Tuple.Create(99, 0, part.TagNumber);
				}
			}
		}

		public int DeletePart(int id, string connectionString)
		{


			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				try
				{
					int returnValue;
					connection.Open();
					var param = new DynamicParameters(new { SCEPartId = id });
					param.Add("returnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
					connection.Execute("DeleteSCEPart", param, commandType: CommandType.StoredProcedure);
					returnValue = param.Get<int>("returnValue");
					connection.Close();
					return returnValue;

				}
				catch (Exception e)
				{
					return 99;
				}

			}

		}

        public IEnumerable<Models.Category> GetUserCategory(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    //DynamicParameters param = new DynamicParameters(new { keyword = q, SCEDetailId = eqDetailId, locationId = locationId });
                    var result = connection.Query<Models.Category>("GetCategoryUser", commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserCategoryNonMember(int categoryId, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { categoryId = categoryId });
                    var result = connection.Query<Models.CategoryUserMemberNonMember>("GetUserCategoryNonMember", param,commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserProfile(string userName, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { userName = userName });
                    var result = connection.Query<Models.CategoryUserMemberNonMember>("GetUserProfile", param, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public IEnumerable<Models.CategoryUserMemberNonMember> GetUserCategoryMember(int categoryId, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { categoryId = categoryId });
                    var result = connection.Query<Models.CategoryUserMemberNonMember>("GetUserCategoryMember", param,commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public IEnumerable<Models.CategoryUserMemberNonMember> UpdateUserCategory(string userId, int categoryId, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DynamicParameters param = new DynamicParameters(new { categoryId = categoryId, userId = userId });
                    var result = connection.Query<Models.CategoryUserMemberNonMember>("UpdateUserCategory", param, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return result;

                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
    }
}
