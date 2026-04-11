using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using RepairtrackS.Models;
using static OpenCvSharp.Stitcher;
using Person = RepairtrackS.Models.Person;
using Status = RepairtrackS.Models.Status;

namespace RepairtrackB.Service
    {
    public class FeService
        {
        private readonly HttpClient _http;
        public FeService (HttpClient http)
            {
            _http = http;
            }
        #region Login
        public async Task<Store> LoginStoreAsync (Store store)
            {
            var response = await _http.PostAsJsonAsync ("api/LoginStore", store);
            if (response.IsSuccessStatusCode)
                {
                Store? storex = await response.Content.ReadFromJsonAsync<Store> ();
                return storex ?? new Store ();
                }
            else
                {
                return new Store ();
                }
            }
        public async Task<bool> LoginRepairmanAsync (Repairman repairman)
            {
            var response = await _http.PostAsJsonAsync ("api/LoginRepairman", repairman);
            return response.IsSuccessStatusCode ? true: false; 
            }
        public async Task<Person> CheckPersonAsync (string mobileNumber)
            {
            var response = await _http.PostAsJsonAsync ("api/CheckPerson", mobileNumber);
            if (response.IsSuccessStatusCode)
                {
                Person person = await response.Content.ReadFromJsonAsync<Person> ();
                return person;
                }
            else
                {
                return new Person ();
                }
            }
        public async Task<Person> LoginCustomerAsync (Person person)
            {
            var response = await _http.PostAsJsonAsync ("api/LoginCustomer", person);
            if (response.IsSuccessStatusCode)
                {
                Person? personx = await response.Content.ReadFromJsonAsync<Person> ();
                return personx ?? new Person ();
                }
            else
                {
                return new Person ();
                }
            }
        #endregion
        #region Carrier
        public async Task<List<Carrier>> Read_CarriersAsync ()
            {
            var response = await _http.PostAsync ("api/Read_Carriers", null);
            if (response.IsSuccessStatusCode)
                {
                List<Carrier> lstCarriers = await response.Content.ReadFromJsonAsync<List<Carrier>> ();
                return lstCarriers;
                }
            else
                {
                return new List<Carrier> ();
                }
            }
        #endregion
        #region Store
        public async Task<bool> Create_StoreAsync (Store store)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Store", store);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<List<Store>> Read_StoresAsync (int carrierId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_Stores", carrierId);
            if (response.IsSuccessStatusCode)
                {
                List<Store> lstStores = await response.Content.ReadFromJsonAsync<List<Store>> ();
                return lstStores;
                }
            else
                {
                return new List<Store> ();
                }
            }
        public async Task<Store> Read_StoreAsync (int storeId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_Store", storeId);
            if (response.IsSuccessStatusCode)
                {
                Store store = await response.Content.ReadFromJsonAsync<Store> ();
                return store;
                }
            else
                {
                return new Store ();
                }
            }
        public async Task<bool> Update_StoreAsync (Store store)
            {
            var response = await _http.PostAsJsonAsync ("api/Update_Store", store);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<bool> Delete_StoreAsync (int storeId)
            {
            var response = await _http.PostAsJsonAsync ("api/Delete_Store", storeId);
            return response.IsSuccessStatusCode ? true : false;
            }
        #endregion
        #region Repairman
        public async Task<bool> Create_StoreRepairmanAsync (Repairman repairman)
            {
            Console.WriteLine ($"FE   ------ Id: {repairman.RepairmanId}  StoreId: {repairman.StoreId}  PersonId: {repairman.PersonId} Tags: {repairman.RepairmanTags}");
            var response = await _http.PostAsJsonAsync ("api/Create_StoreRepairman", repairman);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<Repairman> Read_RepairmanInfoAsync (int repairmanId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_RepairmanInfo", repairmanId);
            if (response.IsSuccessStatusCode)
                {
                Repairman repairman = await response.Content.ReadFromJsonAsync<Repairman> ();
                return repairman;
                }
            else
                {
                return new Repairman ();
                }
            }
        public async Task<List<Repairman>> Read_RepairmenOfStoreAsync (int storeId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_RepairmenOfStore", storeId);
            if (response.IsSuccessStatusCode)
                {
                List<Repairman> lstRepairmen = await response.Content.ReadFromJsonAsync<List<Repairman>> ();
                return lstRepairmen;
                }
            else
                {
                return new List<Repairman> ();
                }
            }
        public async Task<Repairman> Check_RepairmanExistsAsync (Repairman rep)
            {
            var response = await _http.PostAsJsonAsync ("api/Check_RepairmanExists", rep);
            if (response.IsSuccessStatusCode)
                {
                Repairman repairman = await response.Content.ReadFromJsonAsync<Repairman> ();
                return repairman;
                }
            else
                {
                return new Repairman ();
                }
            }
        public async Task<bool> Update_StoreRepairmanAsync (Repairman rep)
            {
            var response = await _http.PostAsJsonAsync ("api/Update_StoreRepairman", rep);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<bool> Delete_StoreRepairmanAsync (int repairmanId)
            {
            var response = await _http.PostAsJsonAsync ("api/Delete_StoreRepairman", repairmanId);
            return response.IsSuccessStatusCode ? true : false;
            }
        #endregion
        #region Person
        public async Task<bool> Create_PersonAsync (Person person)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Person", person);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<List<Person>> Read_CustomersOfRepairmanAsync (int repairmanId)
            {
            return new List<Person> ();
            }
        public async Task<bool> Update_PersonAsync (Person person)
            {
            return true;
            }
        public async Task<bool> Delete_PersonAsync (int personId)
            {
            return true;
            }
        #endregion
        #region DeviceType
        public async Task<bool> Create_DeviceTypeAsync (string deviceTypeName)
            {
            return true;
            }
        public async Task<List<DeviceType>> Read_DeviceTypesAsync (int carrierId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_DeviceTypes", carrierId);
            if (response.IsSuccessStatusCode)
                {
                List<DeviceType> lstDeviceTypes = await response.Content.ReadFromJsonAsync<List<DeviceType>> ();
                return lstDeviceTypes ?? new List<DeviceType> ();
                }
            else
                {
                return new List<DeviceType> ();
                }
            }
        public async Task<bool> Update_DeviceTypeAsync (DeviceType deviceType)
            {
            return true;
            }
        public async Task<bool> Delete_DeviceTypeAsync (int deviceTypeId)
            {
            return true;
            }
        #endregion
        #region Brand
        public async Task<bool> Create_BrandAsync (string deviceBrandName)
            {
            return true;
            }
        public async Task<List<DeviceBrand>> Read_BrandsAsync (int carrierId)
            {
            var response = await _http.PostAsJsonAsync ("api/Read_Brands", carrierId);
            if (response.IsSuccessStatusCode)
                {
                List<DeviceBrand> lstDeviceBrands = await response.Content.ReadFromJsonAsync<List<DeviceBrand>> ();
                return lstDeviceBrands ?? new List<DeviceBrand> ();
                }
            else
                {
                return new List<DeviceBrand> ();
                }
            }
        public async Task<bool> Update_DeviceBrandAsync (DeviceBrand deviceBrand)
            {
            return true;
            }
        public async Task<bool> Delete_DeviceBrandAsync (int deviceBrandId)
            {
            return true;
            }
        #endregion
        #region Order
        public async Task<bool> Create_OrderAsync (Order order)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Order", order);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<List<Order>> Read_OrdersAsync (int id, string mode)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Orders?mode={mode}", id);
            if (response.IsSuccessStatusCode)
                {
                List<Order>? lstOrders = await response.Content.ReadFromJsonAsync <List<Order>> ();
                return lstOrders ?? new List<Order> ();
                }
            else
                {
                return new List<Order> ();
                }
            }
        public async Task<Order> Read_OrderAsync (int orderId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Order", orderId);
            if (response.IsSuccessStatusCode)
                {
                Order? order = await response.Content.ReadFromJsonAsync <Order> ();
                return order ?? new Order ();
                }
            else
                {
                return new Order ();
                }
            }
        public async Task<bool> Update_OrderAsync (Order order)
            {
            return true;
            }
        public async Task<bool> Delete_OrderAsync (int orderId)
            {
            return true;
            }
        #endregion
        #region Stata
        public async Task<List<string>> Read_StatusTemplatesAsync ()
            {
            var response = await _http.PostAsync ($"api/Read_StatusTemplates", null);
            if (response.IsSuccessStatusCode)
                {
                List<string>? lstStatusTemplates = await response.Content.ReadFromJsonAsync<List<string>> ();
                return lstStatusTemplates ?? new List<string> ();
                }
            else
                {
                return new List<string> ();
                }
            }
        public async Task<bool> Create_StatusAsync (Status status)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Status",status);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<List<Status>> Read_StataAsync (int id, string mode)
            {
            return new List<Status> ();
            }
        public async Task<bool> Update_StatusAsync (Status status)
            {
            return true;
            }
        public async Task<bool> Delete_StatusAsync (int statusId)
            {
            return true;
            }
        #endregion
        #region Chat
        public async Task<bool> Create_ChatAsync (Chat chat)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Chat", chat);
            return response.IsSuccessStatusCode ? true : false;
            }
        public async Task<List<Chat>> Read_ChatsAsync (int id, string mode)
            {
            return new List<Chat> ();
            }
        public async Task<bool> Update_ChatAsync (Chat chat)
            {
            return true;
            }
        public async Task<bool> Delete_ChatAsync (int chatId)
            {
            return true;
            }
        #endregion
        #region City
        public async Task<List<City>> Read_CitiesAsync ()
            {
            var response = await _http.PostAsync ("api/Read_Cities", null);
            if (response.IsSuccessStatusCode)
                {
                List<City> lstCities = await response.Content.ReadFromJsonAsync<List<City>> ();
                return lstCities;
                }
            else
                {
                return new List<City> ();
                }
            }
        #endregion
        }
    }
