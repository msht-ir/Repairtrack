using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.Data.SqlClient;
using RepairtrackS.Models;
using Chat = RepairtrackS.Models.Chat;
using City = RepairtrackS.Models.City;
using Order = RepairtrackS.Models.Order;
using Person = RepairtrackS.Models.Person;
using Status = RepairtrackS.Models.Status;

namespace RepairtrackB.Services2Backend
    {
    public class BeService : BeIService
        {
        private readonly IConfiguration _config;
        public BeService (IConfiguration config) => _config = config;
        #region Login
        public async Task<Store> LoginStoreAsync (Store store)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT StoreId, StoreName, StoreUserName, StorePassword, StorePhoneNumber, StoreAddress, StoreWorkingTime, CityId, StoreRating, StoreTags FROM Stores WHERE StoreUserName=@storeusername AND StorePassword=@storepassword";
            using SqlConnection cnn = new (connString);
            Store storex = new Store();
            try
                {
                await cnn.OpenAsync ();
                SqlCommand cmd = new (sql, cnn);
                cmd.Parameters.AddWithValue ("@storeusername", store.StoreUserName);
                cmd.Parameters.AddWithValue ("@storepassword", store.StorePassword);
                SqlDataReader reader = await cmd.ExecuteReaderAsync ();
                while (await reader.ReadAsync ())
                    {
                    if ((store.StoreUserName.ToLower () == reader.GetString (2).ToLower ()) && (store.StorePassword == reader.GetString (3)))
                        {
                        storex.StoreId = reader.GetInt32 (0);
                        storex.StoreName = reader.GetString (1);
                        storex.StoreUserName = reader.GetString (2);
                        storex.StorePassword = reader.GetString (3);
                        storex.StorePhoneNumber = reader.GetString (4);
                        storex.StoreAddress = reader.GetString (5);
                        storex.StoreWorkingTime = reader.GetString (6);
                        storex.CityId = reader.GetInt32 (7);
                        storex.StoreRating = reader.GetInt32 (8);
                        storex.StoreTags = reader.GetInt32 (9);
                        }
                    }
                await cnn.CloseAsync ();
                if (storex.StoreId > 0)
                    {
                    return storex;
                    }
                return storex;
                }
            catch (Exception ex)
                {
                Console.WriteLine ("Login_Store error: " + ex.Message);
                cnn.Close ();
                return storex;
                }
            }
        public async Task<bool> LoginRepairmanAsync (Repairman repairman)
            {
            //check if Personid and StoreId exists in Repairmen Table? then get Person info and return
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT TOP (1) r.RepairmanId, r.StoreId, r.PersonId
                           From Repairmen r
                           INNER JOIN Persons p ON r.PersonId = p.PersonId
                           WHERE r.StoreId=@storeid AND r.PersonId=@personid 
                           ORDER BY r.RepairmanId";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("@storeid", repairman.StoreId);
            cmd.Parameters.AddWithValue ("@personid", repairman.PersonId);
            SqlDataReader reader = cmd.ExecuteReader ();
            Repairman rep = new Repairman ();
            while (await reader.ReadAsync ())
                {
                rep.RepairmanId = reader.GetInt32 (0);
                rep.StoreId = reader.GetInt32 (1);
                rep.PersonId = reader.GetInt32 (2);
                }
            if (rep.RepairmanId > 0)
                {
                return true;
                }
            else
                {
                return false;
                } 
            }
        public async Task<Person> CheckPersonAsync (Int64 mobileNumber)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT PersonId, PersonName, PersonMobile, PersonPassword, PersonEmail, PersonAddress FROM Persons WHERE PersonMobile=@personmobile";
            using SqlConnection cnn = new (connString);
            List<Store> lstStores = new List<Store> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("@personmobile", mobileNumber);
            SqlDataReader reader = cmd.ExecuteReader ();
            Person person = new Person ();
            while (await reader.ReadAsync ())
                {
                person.PersonId = reader.GetInt32 (0);
                person.PersonName = reader.GetString (1);
                person.PersonMobile = reader.GetInt64 (2);
                person.PersonPassword = reader.GetInt32 (3);
                person.PersonEmail = reader.GetString (4);
                person.PersonAddress = reader.GetString (5);
                }
            return person;
            }
        public async Task<Person> LoginCustomerAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PersonId, PersonName, PersonMobile, PersonPassword, PersonEmail, PersonAddress
                           FROM Persons 
                           WHERE PersonMobile=@personmobile AND PersonPassword=@personpassword";
            using SqlConnection cnn = new (connString);
            Person personOut = new ();
            try
                {
                await cnn.OpenAsync ();
                SqlCommand cmd = new (sql, cnn);
                cmd.Parameters.AddWithValue ("@personmobile", person.PersonMobile);
                cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
                SqlDataReader reader = await cmd.ExecuteReaderAsync ();
                while (await reader.ReadAsync ())
                    {
                    if ((person.PersonMobile == reader.GetInt64 (2)) && (person.PersonPassword == reader.GetInt32 (3)))
                        {
                        personOut.PersonId = reader.GetInt32 (0);
                        personOut.PersonName = reader.GetString (1);
                        personOut.PersonMobile = reader.GetInt64 (2);
                        personOut.PersonPassword = reader.GetInt32 (3);
                        personOut.PersonEmail = reader.GetString (4);
                        personOut.PersonAddress = reader.GetString (5);
                        }
                    }
                await cnn.CloseAsync ();
                if (personOut.PersonId > 0)
                    {
                    return personOut;
                    }
                else
                    {
                    return new Person();
                    }
                }
            catch (Exception ex)
                {
                Console.WriteLine ("LoginAsTeacher error: " + ex.Message);
                cnn.Close ();
                return new Person ();
                }
            }
        #endregion
        #region Carrier
        public async Task<List<Carrier>> Read_CarriersAsync ()
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT CarrierId, CarrierName FROM Carriers ORDER BY CarrierName";
            using SqlConnection cnn = new (connString);
            List<Carrier> lstCarriers = new List<Carrier> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstCarriers.Add (new Carrier
                    {
                    CarrierId = reader.GetInt32 (0),
                    CarrierName = reader.GetString (1)
                    });
                }
            return lstCarriers;
            }
        #endregion
        #region Store
        public async Task<bool> Create_StoreAsync (Store store)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Stores (CarrierId, StoreName, StoreUserName, StorePassword, StorePhoneNumber, StoreAddress, StoreWorkingTime, CityId, StoreRating, StoreTags, StoreAds1, StoreAds2)
                            VALUES (@carrierid, @storename, @storeusername, @storepassword, @storephonenumber, @storeaddress, @storeworkingtime, @cityid, @storerating, @storetags, @storeads1, @storeads2)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@carrierid", store.CarrierId);
            cmd.Parameters.AddWithValue ("@storename", store.StoreName);
            cmd.Parameters.AddWithValue ("@storeusername", store.StoreUserName);
            cmd.Parameters.AddWithValue ("@storepassword", store.StorePassword);
            cmd.Parameters.AddWithValue ("@storephonenumber", store.StorePhoneNumber);
            cmd.Parameters.AddWithValue ("@storeaddress", store.StoreAddress);
            cmd.Parameters.AddWithValue ("@storeworkingtime", store.StoreWorkingTime);
            cmd.Parameters.AddWithValue ("@cityid", store.CityId);
            cmd.Parameters.AddWithValue ("@storerating", store.StoreRating);
            cmd.Parameters.AddWithValue ("@storetags", store.StoreTags);
            cmd.Parameters.AddWithValue ("@storeads1", store.StoreAds1);
            cmd.Parameters.AddWithValue ("@storeads2", store.StoreAds2);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Store>> Read_StoresAsync (int carrierId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT StoreId, CarrierId, StoreName, StoreUserName, StorePassword, StorePhoneNumber, StoreAddress, StoreWorkingTime, CityId, StoreRating, StoreTags FROM Stores WHERE Carrierid=@carrierid ORDER BY StoreName";
            using SqlConnection cnn = new (connString);
            List<Store> lstStores = new List<Store> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("carrierid", carrierId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstStores.Add (new Store
                    {
                    StoreId = reader.GetInt32 (0),
                    CarrierId = reader.GetInt32 (1),
                    StoreName = reader.GetString (2),
                    StoreUserName = reader.GetString (3),
                    StorePassword = reader.GetString (4),
                    StorePhoneNumber = reader.GetString (5),
                    StoreAddress = reader.GetString (6),
                    StoreWorkingTime = reader.GetString (7),
                    CityId = reader.GetInt32 (8),
                    StoreRating = reader.GetInt32 (9),
                    StoreTags = reader.GetInt32 (10),
                    Repairmen = new List<Repairman> ()
                    });
                }
            return lstStores;
            }
        public async Task<Store> Read_StoreAsync (int storeId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT StoreId, CarrierId, CityId, StoreName, StoreUserName, StorePassword, StorePhoneNumber, StoreAddress, StoreWorkingTime, StoreAds1, StoreAds2, StoreRating, StoreTags FROM Stores WHERE StoreId=@storeid";
            using SqlConnection cnn = new (connString);
            Store store = new Store ();
            try
                {
                await cnn.OpenAsync ();
                SqlCommand cmd = new SqlCommand (sql, cnn);
                cmd.Parameters.AddWithValue ("@storeid", storeId);
                SqlDataReader reader = cmd.ExecuteReader ();
                while (await reader.ReadAsync ())
                    {
                    store.StoreId = reader.GetInt32 (0);
                    store.CarrierId = reader.GetInt32 (1);
                    store.CityId = reader.GetInt32 (2);
                    store.StoreName = reader.GetString (3);
                    store.StoreUserName = reader.GetString (4);
                    store.StorePassword = reader.GetString (5);
                    store.StorePhoneNumber = reader.GetString (6);
                    store.StoreAddress = reader.GetString (7);
                    store.StoreWorkingTime = reader.GetString (8);
                    store.StoreAds1 = reader.GetString (9);
                    store.StoreAds2 = reader.GetString (10);
                    store.StoreRating = reader.GetInt32 (11);
                    store.StoreTags = reader.GetInt32 (12);
                    store.Repairmen = new List<Repairman> ();
                    }
                return store;
                }
            catch (Exception ex)
                {
                Console.WriteLine (ex.ToString ());
                return new Store ();
                }
            }
        public async Task<bool> Update_StoreAsync (Store store)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Stores
                            SET StoreName=@storename, StoreUserName=@storeusername, StorePassword=@storepassword, StorePhoneNumber=@storephonenumber, StoreAddress=@storeaddress, StoreWorkingTime=@storeworkingtime, StoreAds1=@storeads1, StoreAds2=@storeads2, CityId=@cityid, StoreRating=@storerating, StoreTags=@storetags
                            WHERE StoreId=@storeid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@storename", store.StoreName);
            cmd.Parameters.AddWithValue ("@storeusername", store.StoreUserName);
            cmd.Parameters.AddWithValue ("@storepassword", store.StorePassword);
            cmd.Parameters.AddWithValue ("@storephonenumber", store.StorePhoneNumber);
            cmd.Parameters.AddWithValue ("@storeaddress", store.StoreAddress);
            cmd.Parameters.AddWithValue ("@storeworkingtime", store.StoreWorkingTime);
            cmd.Parameters.AddWithValue ("@storeads1", store.StoreAds1);
            cmd.Parameters.AddWithValue ("@storeads2", store.StoreAds2);
            cmd.Parameters.AddWithValue ("@cityid", store.CityId);
            cmd.Parameters.AddWithValue ("@storerating", store.StoreRating);
            cmd.Parameters.AddWithValue ("@storetags", store.StoreTags);
            cmd.Parameters.AddWithValue ("@storeid", store.StoreId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_StoreAsync (int storeId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM Stores WHERE StoreId=@storeid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@storeid", storeId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Repairman
        public async Task<bool> Create_StoreRepairmanAsync (Repairman repairman)
            {
            try
                {
                string? connString = _config.GetConnectionString ("cnni");
                string sql = @"INSERT INTO Repairmen (StoreId, PersonId, RepairmanTags)
                                VALUES (@storeid, @personid, 1)";
                using SqlConnection cnn = new (connString);
                await cnn.OpenAsync ();
                SqlCommand cmd = new (sql, cnn);
                cmd.Parameters.AddWithValue ("@storeid", repairman.StoreId);
                cmd.Parameters.AddWithValue ("@personid", repairman.PersonId);
                int i = await cmd.ExecuteNonQueryAsync ();
                await cnn.CloseAsync ();
                return true;
                }
            catch (Exception ex)
                {
                Console.WriteLine ("SALAM!" + ex.ToString());
                return false;
                }
            }
        public async Task<Repairman> Read_RepairmanInfoAsync (int repairmanId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT r.RepairmanId, r.StoreId, r.PersonId, r.RepairmanTags, s.StoreName, p.PersonName, p.PersonMobile 
                           FROM Repairmen r
                           INNER JOIN Stores s ON r.StoreId = s.StoreId
                           INNER JOIN Persons p ON r.PersonId = p.PersonId
                           WHERE r.RepairmanId=@repairmanid";
            using SqlConnection cnn = new (connString);
            Repairman repairman = new Repairman ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("repairmanid", repairmanId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                repairman.RepairmanId = reader.GetInt32 (0);
                repairman.StoreId = reader.GetInt32 (1);
                repairman.PersonId = reader.GetInt32 (2);
                repairman.RepairmanTags = reader.GetInt32 (3);
                repairman.StoreName = reader.GetString (4);
                repairman.PersonName = reader.GetString (5);
                repairman.Username = reader.GetInt64 (6);
                repairman.lstOrders = new List<Order>();
                }
            await cnn.CloseAsync ();
            return repairman;
            }
        public async Task<List<Repairman>> Read_RepairmenOfStoreAsync (int storeId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT r.RepairmanId, r.StoreId, r.PersonId, r.RepairmanTags, s.StoreName, p.PersonName, p.PersonMobile 
                           FROM Repairmen r
                           INNER JOIN Stores s ON r.StoreId = s.StoreId
                           INNER JOIN Persons p ON r.PersonId = p.PersonId
                           WHERE r.StoreId=@storeid AND (r.RepairmanTags & 2) = 0";
            using SqlConnection cnn = new (connString);
            List<Repairman> lstRepairmen = new List<Repairman> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("storeid", storeId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstRepairmen.Add (new Repairman
                    {
                    RepairmanId = reader.GetInt32 (0),
                    StoreId = reader.GetInt32 (1),
                    PersonId = reader.GetInt32 (2),
                    RepairmanTags = reader.GetInt32 (3),
                    StoreName = reader.GetString (4),
                    PersonName = reader.GetString (5),
                    Username = reader.GetInt64 (6)
                    });
                }
            await cnn.CloseAsync ();
            return lstRepairmen;
            }
        public async Task<Repairman> Check_RepairmanExistsAsync (Repairman rep)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT r.RepairmanId, r.StoreId, r.PersonId, r.RepairmanTags, s.StoreName, p.PersonName, p.PersonMobile 
                           FROM Repairmen r
                           INNER JOIN Stores s ON r.StoreId = s.StoreId
                           INNER JOIN Persons p ON r.PersonId = p.PersonId
                           WHERE r.StoreId=@storeid AND r.PersonId=@personid";
            using SqlConnection cnn = new (connString);
            Repairman repairman = new Repairman ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("storeid", rep.StoreId);
            cmd.Parameters.AddWithValue ("personid", rep.PersonId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                repairman.RepairmanId = reader.GetInt32 (0);
                repairman.StoreId = reader.GetInt32 (1);
                repairman.PersonId = reader.GetInt32 (2);
                repairman.RepairmanTags = reader.GetInt32 (3);
                repairman.StoreName = reader.GetString (4);
                repairman.PersonName = reader.GetString (5);
                repairman.Username = reader.GetInt64 (6);
                repairman.lstOrders = new List<Order> ();
                }
            await cnn.CloseAsync ();
            return repairman;
            }
        public async Task<bool> Update_StoreRepairmanAsync (Repairman repairman)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Repairmen SET StoreId=@storeid, PersonId=@personid, RepairmanTags=@repairmantags
                            WHERE RepairmanId=@repairmanid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@storeid", repairman.StoreId);
            cmd.Parameters.AddWithValue ("@personid", repairman.PersonId);
            cmd.Parameters.AddWithValue ("@repairmantags", repairman.RepairmanTags);
            cmd.Parameters.AddWithValue ("@repairmanid", repairman.RepairmanId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_StoreRepairmanAsync (int repairmanId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"Update Repairmen SET RepairmanTags = (RepairmanTags | 2)
                           WHERE RepairmanId = @repairmanid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@repairmanid", repairmanId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Person
        public async Task<bool> Create_PersonAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Persons (PersonName, PersonMobile, PersonPassword, PersonEmail, PersonAddress)
                            VALUES (@personname, @personmobile, @personpassword, @personemail, @personaddress)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personname", person.PersonName);
            cmd.Parameters.AddWithValue ("@personmobile", person.PersonMobile);
            cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
            cmd.Parameters.AddWithValue ("@personemail", person.PersonEmail);
            cmd.Parameters.AddWithValue ("@personaddress", person.PersonAddress);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Person>> Read_CustomersAsync (int id)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PersonId, PersonName, PersonMobile, PersonPassword, PersonEmail, PersonAddress
                           FROM Persons p
                           INNER JOIN Orders o ON o.CustomerId = p.PersonId
                           WHERE o.RepairmanId=@repairmanid";
            using SqlConnection cnn = new (connString);
            List<Person> lstCustomers = new List<Person> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("repairmanid", id);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstCustomers.Add (new Person
                    {
                    PersonId = reader.GetInt32 (0),
                    PersonName = reader.GetString (1),
                    PersonMobile = reader.GetInt64 (2),
                    PersonPassword = reader.GetInt32 (3),
                    PersonEmail = reader.GetString (4),
                    PersonAddress = reader.GetString (5),
                    });
                }
            return lstCustomers;
            }
        public async Task<bool> Update_PersonAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Persons (PersonName=@personname, PersonMobile=@personmobile, PersonPassword=@personpassword, PersonEmail=@personemail, PersonAddress=@personaddress)
                           WHERE PersonId=@personid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personname", person.PersonName);
            cmd.Parameters.AddWithValue ("@personmobile", person.PersonMobile);
            cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
            cmd.Parameters.AddWithValue ("@personemail", person.PersonEmail);
            cmd.Parameters.AddWithValue ("@personaddress", person.PersonAddress);
            cmd.Parameters.AddWithValue ("@personid", person.PersonId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_PersonAsync (int personId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"DELETE FROM Persons WHERE PersonId=@personid;
                           DELETE FROM Repairmen WHERE PersonId=@personid;
                           DELETE FROM Orders WHERE CustomerId=@personid;
                           DELETE From Chats WHERE ChatSenderId=@personid;";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personod", personId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region DeviceType
        public async Task<bool> Create_DeviceTypeAsync (string deviceTypeName)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "INSERT INTO DeviceTypes (DeviceTypeName) VALUES (@devicetypename)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicetypename", deviceTypeName);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<DeviceType>> Read_DeviceTypesAsync (int carrierId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT DeviceTypeId, CarrierId, DeviceTypeName FROM DeviceTypes WHERE CarrierId=@carrierid";
            using SqlConnection cnn = new (connString);
            List<DeviceType> lstDeviceTypes = new List<DeviceType> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("carrierid", carrierId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstDeviceTypes.Add (new DeviceType
                    {
                    DeviceTypeId = reader.GetInt32 (0),
                    CarrierId = reader.GetInt32 (1),
                    DeviceTypeName = reader.GetString (2),
                    });
                }
            return lstDeviceTypes;
            }
        public async Task<bool> Update_DeviceTypeAsync (DeviceType deviceType)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "UPDATE DeviceTypes SET DeviceTypeName=@devicetypename WHERE DeviceTypeId=@devicetypeid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicetypename", deviceType.DeviceTypeName);
            cmd.Parameters.AddWithValue ("@devicetypeid", deviceType.DeviceTypeId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_DeviceTypeAsync (int deviceTypeId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELETE FROM DeviceTypes WHERE DeviceTypeId=@devicetypeid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicetypeid", deviceTypeId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Brand
        public async Task<bool> Create_BrandAsync (string deviceBrandName)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "INSERT INTO DeviceBrands (DeviceBrandName) VALUES (@devicebrandname)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicebrandname", deviceBrandName);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<DeviceBrand>> Read_BrandsAsync (int carrierId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT DeviceBrandId, CarrierId, DeviceBrandName FROM DeviceBrands WHERE CarrierId=@carrierid ORDER BY DeviceBrandName";
            using SqlConnection cnn = new (connString);
            List<DeviceBrand> lstDeviceBrands = new List<DeviceBrand> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("carrierid", carrierId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstDeviceBrands.Add (new DeviceBrand
                    {
                    DeviceBrandId = reader.GetInt32 (0),
                    CarrierId = reader.GetInt32 (1),
                    DeviceBrandName = reader.GetString (2)
                    });
                }
            return lstDeviceBrands;
            }
        public async Task<bool> Update_DeviceBrandAsync (DeviceBrand deviceBrand)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "UPDATE DeviceBrands SET DeviceBrandName=@devicebrandname WHERE DeviceBrandId=@devicebrandid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicebrandname", deviceBrand.DeviceBrandName);
            cmd.Parameters.AddWithValue ("@devicebrandid", deviceBrand.DeviceBrandId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_DeviceBrandAsync (int deviceBrandId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELETE FROM DeviceBrands WHERE DeviceBrandId=@devicebrandid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@devicebrandid", deviceBrandId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Order
        public async Task<bool> Create_OrderAsync (Order order)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Orders (OrderDateTime, RepairmanId, CustomerId, DeviceTypeId, DeviceBrandId, OrderDetail, OrderTags) 
                           VALUES (@orderdatetime, @repairmanid, @customerid, @devicetypeid, @devicebrandid, @orderdetail, @ordertags)";

            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderdatetime", order.OrderDateTime);
            cmd.Parameters.AddWithValue ("@repairmanid", order.RepairmanId);
            cmd.Parameters.AddWithValue ("@customerid", order.CustomerId);
            cmd.Parameters.AddWithValue ("@devicetypeid", order.DeviceTypeId);
            cmd.Parameters.AddWithValue ("@devicebrandid", order.DeviceBrandId);
            cmd.Parameters.AddWithValue ("@orderdetail", order.OrderDetail);
            cmd.Parameters.AddWithValue ("@ordertags", order.OrderTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Order>> Read_OrdersAsync (int id, string mode)
            {
            //mode:customer-repairman
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT o.OrderId, o.OrderDateTime, o.RepairmanId, o.CustomerId, o.DeviceTypeId, o.DeviceBrandId, o.OrderDetail, o.OrderTags 
                           ,dv.DeviceTypeName, br.DeviceBrandName, pr.PersonName, ct.PersonName, ct.PersonMobile
                           FROM Orders o
                           INNER JOIN Repairmen rm ON o.RepairmanId=rm.RepairmanId
                           INNER JOIN Persons ct ON o.CustomerId=ct.PersonId
                           INNER JOIN Persons pr ON rm.PersonId=pr.PersonId
                           INNER JOIN DeviceTypes dv ON o.DeviceTypeId=dv.DeviceTypeId
                           INNER JOIN DeviceBrands br ON o.DeviceBrandId=br.DeviceBrandId                           
                           ";
            switch (mode)
                {
                case "store":
                        {
                        sql += "WHERE o.RepairmanId IN (SELECT RepairmanId FROM Repairmen WHERE StoreId=@id) ORDER BY o.OrderDateTime DESC";
                        break;
                        }
                case "repairman":
                        {
                        sql += "WHERE o.RepairmanId=@id AND (o.OrderTags & 1) = 1 ORDER BY o.OrderDateTime DESC";
                        break;
                        }
                case "customer":
                        {
                        sql += "WHERE o.CustomerId=@id ORDER BY o.OrderDateTime DESC";
                        break;
                        }
                }
            List<Order> lstOrders = new List<Order> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@id", id);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstOrders.Add (new Order
                    {
                    OrderId = reader.GetInt32 (0),
                    OrderDateTime = reader.GetString (1),
                    RepairmanId = reader.GetInt32 (2),
                    CustomerId = reader.GetInt32 (3),
                    DeviceTypeId = reader.GetInt32 (4),
                    DeviceBrandId = reader.GetInt32 (5),
                    OrderDetail = reader.GetString (6),
                    OrderTags = reader.GetInt32 (7),
                    DeviceTypeName = reader.GetString (8),
                    DeviceBrandName = reader.GetString (9),
                    RepairmanName = reader.GetString (10),
                    CustomerName = reader.GetString (11),
                    CustomerMobile = reader.GetInt64 (12)
                    });
                }
            await cnn.CloseAsync ();
            return lstOrders;
            }
        public async Task<Order> Read_OrderAsync (int orderId)
            {
            //mode:customer-repairman
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT o.OrderId, o.OrderDateTime, o.RepairmanId, o.CustomerId, o.DeviceTypeId, o.DeviceBrandId, o.OrderDetail, o.OrderTags 
                           ,dv.DeviceTypeName, br.DeviceBrandName, pr.PersonName, ct.PersonName, s.StoreName, ct.PersonMobile
                           FROM Orders o
                           INNER JOIN Repairmen rm ON o.RepairmanId=rm.RepairmanId
                           INNER JOIN Stores s ON rm.StoreId = s.StoreId
                           INNER JOIN Persons ct ON o.CustomerId=ct.PersonId
                           INNER JOIN Persons pr ON rm.PersonId=pr.PersonId
                           INNER JOIN DeviceTypes dv ON o.DeviceTypeId=dv.DeviceTypeId
                           INNER JOIN DeviceBrands br ON o.DeviceBrandId=br.DeviceBrandId                           
                           WHERE o.OrderId=@orderid
                           ";
            Order order = new Order ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderid", orderId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                order.OrderId = reader.GetInt32 (0);
                order.OrderDateTime = reader.GetString (1);
                order.RepairmanId = reader.GetInt32 (2);
                order.CustomerId = reader.GetInt32 (3);
                order.DeviceTypeId = reader.GetInt32 (4);
                order.DeviceBrandId = reader.GetInt32 (5);
                order.OrderDetail = reader.GetString (6);
                order.OrderTags = reader.GetInt32 (7);
                order.DeviceTypeName = reader.GetString (8);
                order.DeviceBrandName = reader.GetString (9);
                order.RepairmanName = reader.GetString (10);
                order.CustomerName = reader.GetString (11);
                order.StoreName = reader.GetString (12);
                order.CustomerMobile = reader.GetInt64 (13);
                order.Stata = new List<Status> ();
                order.Chats = new List<Chat> ();
                }
            await cnn.CloseAsync ();
            order.Stata = await Read_StataAsync (order.OrderId, "order");
            order.Chats = await Read_ChatsAsync (order.OrderId, "order");
            foreach(Chat chat in order.Chats)
                {
                Console.WriteLine (chat.ChatText);
                }
            return order;
            }
        public async Task<bool> Update_OrderAsync (Order order)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Orders SET OrderDateTime=@orderdatetime, RepairmanId=@repairmanid, CustomerId=@customerid, DeviceTypeId=@devicetypeid, DeviceBrandId=@devicebrandid, OrderDetail=@orderdetail, OrderTags=@ordertags 
                           WHERE OrderId=@orderid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderdatetime", order.OrderDateTime);
            cmd.Parameters.AddWithValue ("@repairmanid", order.RepairmanId);
            cmd.Parameters.AddWithValue ("@customerid", order.CustomerId);
            cmd.Parameters.AddWithValue ("@devicetypeid", order.DeviceTypeId);
            cmd.Parameters.AddWithValue ("@devicebrandid", order.DeviceBrandId);
            cmd.Parameters.AddWithValue ("@orderdetail", order.OrderDetail);
            cmd.Parameters.AddWithValue ("@ordertags", order.OrderTags);
            cmd.Parameters.AddWithValue ("@orderid", order.OrderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Update_OrderTagsAsync (int orderId, int orderTags)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Orders SET OrderTags=@ordertags WHERE OrderId=@orderid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@ordertags", orderTags);
            cmd.Parameters.AddWithValue ("@orderid", orderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_OrderAsync (int orderId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM Orders WHERE OrderId=@orderid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderid", orderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Stata
        public async Task<List<string>> Read_StatusTemplatesAsync ()
            {
            //mode: order, repairman, customer
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT StatusListId, StatusText FROM StatusList ORDER BY StatusListId";
            List<string> lstStatusTemplates = new List<string> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstStatusTemplates.Add (reader.GetString (1));
                }
            await cnn.CloseAsync ();
            return lstStatusTemplates;
            }
        public async Task<bool> Create_StatusAsync (Status status)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "INSERT INTO Stata (StatusDateTime, OrderId, StatusText) VALUES (@statusdatetime, @orderid, @statustext)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@statusdatetime", status.StatusDateTime);
            cmd.Parameters.AddWithValue ("@orderid", status.OrderId);
            cmd.Parameters.AddWithValue ("@statustext", status.StatusText);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            if(status.StatusText == "تحويل مشتري")
                {
                bool res = await Update_OrderTagsAsync (status.OrderId, 0);
                }
            return true;
            }
        public async Task<List<Status>> Read_StataAsync (int id, string mode)
            {
            //mode: order, repairman, customer
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "";
            //pouya was here
            switch (mode)
                {
                case "order":
                        {
                        sql = "SELECT StatusId, StatusDateTime, OrderId, StatusText FROM Stata WHERE OrderId=@id ORDER BY StatusDateTime DESC, StatusId DESC";
                        break;
                        }
                case "repairman":
                        {
                        sql = "SELECT StatusId, StatusDateTime, OrderId, StatusText FROM Stata INNER JOIN Orders ON Stata.OrderId=Orders.OrderId WHERE RepairmanId=@id ORDER BY StatusDateTime DESC, StatusId DESC";
                        break;
                        }
                case "customer":
                        {
                        sql = "SELECT StatusId, StatusDateTime, OrderId, StatusText FROM Stata INNER JOIN Orders ON Stata.OrderId=Orders.OrderId WHERE CustomerId=@id ORDER BY StatusDateTime DESC, StatusId DESC";
                        break;
                        }
                }
            List<Status> lstStata = new List<Status> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@id", id);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstStata.Add (new Status
                    {
                    StatusId = reader.GetInt32(0),
                    StatusDateTime = reader.GetString (1),
                    OrderId = reader.GetInt32 (2),
                    StatusText = reader.GetString (3)
                    });
                }
            await cnn.CloseAsync ();
            return lstStata;
            }
        public async Task<bool> Update_StatusAsync (Status status)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "UPDATE Stata SET StatusDateTime=@statusdatetime, OrderId=@orderid, StatusText=@statustext WHERE StatusId=statusid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@statusdatetime", status.StatusDateTime);
            cmd.Parameters.AddWithValue ("@orderid", status.OrderId);
            cmd.Parameters.AddWithValue ("@statustext", status.StatusText);
            cmd.Parameters.AddWithValue ("@statusid", status.StatusId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_StatusAsync (int statusId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM Stata WHERE StatusId=@statusid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@statusid", statusId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Chat
        public async Task<bool> Create_ChatAsync (Chat chat)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Chats (OrderId, ChatDateTime, ChatSenderId, ChatText, ChatTags)
                           VALUES (@orderid, @chatdatetime, @chatsenderid, @chattext, @chattags)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderid", chat.OrderId);
            cmd.Parameters.AddWithValue ("@chatdatetime", chat.ChatDateTime);
            cmd.Parameters.AddWithValue ("@chatsenderid", chat.ChatSenderId);
            cmd.Parameters.AddWithValue ("@chattext", chat.ChatText);
            cmd.Parameters.AddWithValue ("@chattags", chat.ChatTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Chat>> Read_ChatsAsync (int id, string mode)
            {
            //mode: order, repaiman, customer
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "";
            switch (mode)
                {
                case "order":
                        {
                        sql = @"SELECT ChatId, OrderId, ChatDateTime, ChatSenderId, ChatText, ChatTags 
                               FROM Chats 
                               WHERE OrderId=@id
                               ORDER BY ChatDateTime DESC";
                        break;
                        }
                case "repairman":
                        {
                        sql = @"SELECT ChatId, OrderId, ChatDateTime, ChatSenderId, ChatText, ChatTags
                                FROM Chats 
                                INNER JOIN Orders ON Chats.OrderId=Orders.OrderId 
                                WHERE RepairmanId=@id
                                ORDER BY ChatDateTime DESC";
                        break;
                        }
                case "customer":
                        {
                        sql = @"SELECT ChatId, OrderId, ChatDateTime, ChatSenderId, ChatText, ChatTags
                                FROM Chats 
                                INNER JOIN Orders ON Chats.OrderId=Orders.OrderId 
                                WHERE CustomerId=@id
                                ORDER BY ChatDateTime DESC";
                        break;
                        }
                }
            List<Chat> lstChats = new List<Chat> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@id", id);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstChats.Add (new Chat
                    {
                    ChatId = reader.GetInt32 (0),
                    OrderId = reader.GetInt32 (1),
                    ChatDateTime = reader.GetString (2),
                    ChatSenderId = reader.GetInt32 (3),
                    ChatText = reader.GetString (4),
                    ChatTags = reader.GetInt32 (5)
                    });
                }
            await cnn.CloseAsync ();
            return lstChats;
            }
        public async Task<bool> Update_ChatAsync (Chat chat)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Chats SET OrderId=@orderid, ChatDateTime=@chatdatetime, ChatSenderId=@chatsenderid, ChatText=@chattext, ChatTags=@chattags
                           WHERE ChatId=@chatid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderid", chat.OrderId);
            cmd.Parameters.AddWithValue ("@chatdatetime", chat.ChatDateTime);
            cmd.Parameters.AddWithValue ("@chatsenderid", chat.ChatSenderId);
            cmd.Parameters.AddWithValue ("@chattext", chat.ChatText);
            cmd.Parameters.AddWithValue ("@chattags", chat.ChatTags);
            cmd.Parameters.AddWithValue ("@chatid", chat.ChatId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_ChatAsync (int chatId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM Chats WHERE ChatId=@chatid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@chatid", chatId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region City
        public async Task<List<City>> Read_CitiesAsync ()
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT CityId, CityName, ProvinceName FROM Cities ORDER BY ProvinceName, CityName";
            List<City> lstCities = new List<City> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstCities.Add (new City
                    {
                    CityId = reader.GetInt32 (0),
                    CityName = reader.GetString (1),
                    ProvinceName = reader.GetString (2)
                    });
                }
            await cnn.CloseAsync ();
            Console.WriteLine ($"BE: lstCities.COUNT = {lstCities.Count}");
            return lstCities;
            }
        #endregion
        public async Task<bool> _DelMe_TempFeedCitiesAsync_DelMe ()
            {
            int i = 0;
            List<City> lstCities = new List<City> ();
            lstCities.Add (new City { CityName = "اردبیل", ProvinceName = "اردبیل" });
            lstCities.Add (new City { CityName = "پارس آباد", ProvinceName = "اردبیل" });
            lstCities.Add (new City { CityName = "خلخال", ProvinceName = "اردبیل" });
            lstCities.Add (new City { CityName = "مشگین شه", ProvinceName = "اردبیل" });
            lstCities.Add (new City { CityName = "اصفهان", ProvinceName = "اصفهان" });
            lstCities.Add (new City { CityName = "خمینی شهر", ProvinceName = "اصفهان" });
            lstCities.Add (new City { CityName = "کاشان", ProvinceName = "اصفهان" });
            lstCities.Add (new City { CityName = "نجف آباد", ProvinceName = "اصفهان" });
            lstCities.Add (new City { CityName = "کرج", ProvinceName = "البرز" });
            lstCities.Add (new City { CityName = "محمدشهر", ProvinceName = "البرز" });
            lstCities.Add (new City { CityName = "نظرآباد", ProvinceName = "البرز" });
            lstCities.Add (new City { CityName = "هشتگرد", ProvinceName = "البرز" });
            lstCities.Add (new City { CityName = "ایلام", ProvinceName = "ایلام" });
            lstCities.Add (new City { CityName = "ایوان", ProvinceName = "ایلام" });
            lstCities.Add (new City { CityName = "آبدانان", ProvinceName = "ایلام" });
            lstCities.Add (new City { CityName = "دهلران", ProvinceName = "ایلام" });
            lstCities.Add (new City { CityName = "تبریز", ProvinceName = "آذربایجان شرقی" });
            lstCities.Add (new City { CityName = "مراغه", ProvinceName = "آذربایجان شرقی" });
            lstCities.Add (new City { CityName = "مرند", ProvinceName = "آذربایجان شرقی" });
            lstCities.Add (new City { CityName = "میانه", ProvinceName = "آذربایجان شرقی" });
            lstCities.Add (new City { CityName = "ارومیه", ProvinceName = "آذربایجان غربی" });
            lstCities.Add (new City { CityName = "خوی", ProvinceName = "آذربایجان غربی" });
            lstCities.Add (new City { CityName = "مهاباد", ProvinceName = "آذربایجان غربی" });
            lstCities.Add (new City { CityName = "میاندوآب", ProvinceName = "آذربایجان غربی" });
            lstCities.Add (new City { CityName = "برازجان", ProvinceName = "بوشهر" });
            lstCities.Add (new City { CityName = "بندر بوشهر", ProvinceName = "بوشهر" });
            lstCities.Add (new City { CityName = "بندر گناوه", ProvinceName = "بوشهر" });
            lstCities.Add (new City { CityName = "خورموج", ProvinceName = "بوشهر" });
            lstCities.Add (new City { CityName = "اسلام شهر", ProvinceName = "تهران" });
            lstCities.Add (new City { CityName = "تهران", ProvinceName = "تهران" });
            lstCities.Add (new City { CityName = "قدس", ProvinceName = "تهران" });
            lstCities.Add (new City { CityName = "گلستان", ProvinceName = "تهران" });
            lstCities.Add (new City { CityName = "بروجن", ProvinceName = "چهار محال و بختیاری" });
            lstCities.Add (new City { CityName = "شهرکرد", ProvinceName = "چهار محال و بختیاری" });
            lstCities.Add (new City { CityName = "فارسان", ProvinceName = "چهار محال و بختیاری" });
            lstCities.Add (new City { CityName = "فرخ شهر", ProvinceName = "چهار محال و بختیاری" });
            lstCities.Add (new City { CityName = "بیرجند", ProvinceName = "خراسان جنوبی" });
            lstCities.Add (new City { CityName = "طبس", ProvinceName = "خراسان جنوبی" });
            lstCities.Add (new City { CityName = "فردوس", ProvinceName = "خراسان جنوبی" });
            lstCities.Add (new City { CityName = "قائن", ProvinceName = "خراسان جنوبی" });
            lstCities.Add (new City { CityName = "نهبندان", ProvinceName = "خراسان جنوبی" });
            lstCities.Add (new City { CityName = "اسفراین", ProvinceName = "خراسان شمالی" });
            lstCities.Add (new City { CityName = "بجنورد", ProvinceName = "خراسان شمالی" });
            lstCities.Add (new City { CityName = "شیروان", ProvinceName = "خراسان شمالی" });
            lstCities.Add (new City { CityName = "گرمه جاجرم", ProvinceName = "خراسان شمالی" });
            lstCities.Add (new City { CityName = "تربت حیدریه", ProvinceName = "خراسانی رضوی" });
            lstCities.Add (new City { CityName = "سبزوار", ProvinceName = "خراسانی رضوی" });
            lstCities.Add (new City { CityName = "مشهد", ProvinceName = "خراسانی رضوی" });
            lstCities.Add (new City { CityName = "نیشابور", ProvinceName = "خراسانی رضوی" });
            lstCities.Add (new City { CityName = "اهواز", ProvinceName = "خوزستان" });
            lstCities.Add (new City { CityName = "آبادان", ProvinceName = "خوزستان" });
            lstCities.Add (new City { CityName = "خرمشهر", ProvinceName = "خوزستان" });
            lstCities.Add (new City { CityName = "دزفول", ProvinceName = "خوزستان" });
            lstCities.Add (new City { CityName = "ابهر", ProvinceName = "زنجان" });
            lstCities.Add (new City { CityName = "خرمدره", ProvinceName = "زنجان" });
            lstCities.Add (new City { CityName = "زنجان", ProvinceName = "زنجان" });
            lstCities.Add (new City { CityName = "قیدار", ProvinceName = "زنجان" });
            lstCities.Add (new City { CityName = "دامغان", ProvinceName = "سمنان" });
            lstCities.Add (new City { CityName = "سمنان", ProvinceName = "سمنان" });
            lstCities.Add (new City { CityName = "شاهرود", ProvinceName = "سمنان" });
            lstCities.Add (new City { CityName = "گرمسار", ProvinceName = "سمنان" });
            lstCities.Add (new City { CityName = "ایرانشهر", ProvinceName = "سیستان و بلوچستان" });
            lstCities.Add (new City { CityName = "چابهار", ProvinceName = "سیستان و بلوچستان" });
            lstCities.Add (new City { CityName = "زابل", ProvinceName = "سیستان و بلوچستان" });
            lstCities.Add (new City { CityName = "زاهدان", ProvinceName = "سیستان و بلوچستان" });
            lstCities.Add (new City { CityName = "جهرم", ProvinceName = "فارس" });
            lstCities.Add (new City { CityName = "شیراز", ProvinceName = "فارس" });
            lstCities.Add (new City { CityName = "کازرون", ProvinceName = "فارس" });
            lstCities.Add (new City { CityName = "لار", ProvinceName = "فارس" });
            lstCities.Add (new City { CityName = "مرودشت", ProvinceName = "فارس" });
            lstCities.Add (new City { CityName = "اقبالیه", ProvinceName = "قزوین" });
            lstCities.Add (new City { CityName = "الوند", ProvinceName = "قزوین" });
            lstCities.Add (new City { CityName = "تاکستان", ProvinceName = "قزوین" });
            lstCities.Add (new City { CityName = "قزوین", ProvinceName = "قزوین" });
            lstCities.Add (new City { CityName = "جعفریه", ProvinceName = "قم" });
            lstCities.Add (new City { CityName = "قم", ProvinceName = "قم" });
            lstCities.Add (new City { CityName = "قنوات", ProvinceName = "قم" });
            lstCities.Add (new City { CityName = "کهک", ProvinceName = "قم" });
            lstCities.Add (new City { CityName = "بانه", ProvinceName = "کردستان" });
            lstCities.Add (new City { CityName = "سقز", ProvinceName = "کردستان" });
            lstCities.Add (new City { CityName = "سنندج", ProvinceName = "کردستان" });
            lstCities.Add (new City { CityName = "مریوان", ProvinceName = "کردستان" });
            lstCities.Add (new City { CityName = "جیرفت", ProvinceName = "کرمان" });
            lstCities.Add (new City { CityName = "رفسنجان", ProvinceName = "کرمان" });
            lstCities.Add (new City { CityName = "سیرجان", ProvinceName = "کرمان" });
            lstCities.Add (new City { CityName = "کرمان", ProvinceName = "کرمان" });
            lstCities.Add (new City { CityName = "اسلام آباد غرب", ProvinceName = "کرمانشاه" });
            lstCities.Add (new City { CityName = "کرمانشاه", ProvinceName = "کرمانشاه" });
            lstCities.Add (new City { CityName = "کنگاور", ProvinceName = "کرمانشاه" });
            lstCities.Add (new City { CityName = "هرسین", ProvinceName = "کرمانشاه" });
            lstCities.Add (new City { CityName = "دهدشت", ProvinceName = "کهگیلویه و بویراحمد" });
            lstCities.Add (new City { CityName = "دوگنبدان", ProvinceName = "کهگیلویه و بویراحمد" });
            lstCities.Add (new City { CityName = "لیکک", ProvinceName = "کهگیلویه و بویراحمد" });
            lstCities.Add (new City { CityName = "یاسوج", ProvinceName = "کهگیلویه و بویراحمد" });
            lstCities.Add (new City { CityName = "بندر ترکمن", ProvinceName = "گلستان" });
            lstCities.Add (new City { CityName = "علی آباد کتول", ProvinceName = "گلستان" });
            lstCities.Add (new City { CityName = "گرگان", ProvinceName = "گلستان" });
            lstCities.Add (new City { CityName = "گنبد کاووس", ProvinceName = "گلستان" });
            lstCities.Add (new City { CityName = "بندر انزلی", ProvinceName = "گیلان" });
            lstCities.Add (new City { CityName = "رشت", ProvinceName = "گیلان" });
            lstCities.Add (new City { CityName = "لاهیجان", ProvinceName = "گیلان" });
            lstCities.Add (new City { CityName = "لنگرود", ProvinceName = "گیلان" });
            lstCities.Add (new City { CityName = "بروجرد", ProvinceName = "لرستان" });
            lstCities.Add (new City { CityName = "خرم‌آباد", ProvinceName = "لرستان" });
            lstCities.Add (new City { CityName = "دورود", ProvinceName = "لرستان" });
            lstCities.Add (new City { CityName = "کوهدشت", ProvinceName = "لرستان" });
            lstCities.Add (new City { CityName = "آمل", ProvinceName = "مازندران" });
            lstCities.Add (new City { CityName = "بابل", ProvinceName = "مازندران" });
            lstCities.Add (new City { CityName = "ساری", ProvinceName = "مازندران" });
            lstCities.Add (new City { CityName = "قائم شهر", ProvinceName = "مازندران" });
            lstCities.Add (new City { CityName = "اراک", ProvinceName = "مرکزی" });
            lstCities.Add (new City { CityName = "خمین", ProvinceName = "مرکزی" });
            lstCities.Add (new City { CityName = "ساوه", ProvinceName = "مرکزی" });
            lstCities.Add (new City { CityName = "محلات", ProvinceName = "مرکزی" });
            lstCities.Add (new City { CityName = "بندر لنگه", ProvinceName = "هرمزگان" });
            lstCities.Add (new City { CityName = "بندرعباس", ProvinceName = "هرمزگان" });
            lstCities.Add (new City { CityName = "دهبارز", ProvinceName = "هرمزگان" });
            lstCities.Add (new City { CityName = "میناب", ProvinceName = "هرمزگان" });
            lstCities.Add (new City { CityName = "تویسرکان", ProvinceName = "همدان" });
            lstCities.Add (new City { CityName = "ملایر", ProvinceName = "همدان" });
            lstCities.Add (new City { CityName = "نهاوند", ProvinceName = "همدان" });
            lstCities.Add (new City { CityName = "همدان", ProvinceName = "همدان" });
            lstCities.Add (new City { CityName = "اردکان", ProvinceName = "یزد" });
            lstCities.Add (new City { CityName = "بافق", ProvinceName = "یزد" });
            lstCities.Add (new City { CityName = "میبد", ProvinceName = "یزد" });
            lstCities.Add (new City { CityName = "یزد", ProvinceName = "یزد" });

            string? connString = _config.GetConnectionString ("cnni");
            using SqlConnection cnn = new (connString);
            foreach (City city in lstCities)
                {
                string sql = "INSERT INTO Cities (CityName, ProvinceName) VALUES ('" + city.CityName + "', '" + city.ProvinceName + "');";
                SqlCommand cmd = new (sql, cnn);
                await cnn.OpenAsync ();
                cmd.Parameters.AddWithValue ("@cityname", "");
                cmd.Parameters.AddWithValue ("@provname", "");
                i = cmd.ExecuteNonQuery ();
                await cnn.CloseAsync ();
                await Task.Delay (1);
                }

            return true;
            }
        }
    }
