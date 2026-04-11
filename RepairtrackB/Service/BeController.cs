using Microsoft.AspNetCore.Mvc;
using RepairtrackB.Services2Backend;
using RepairtrackS.Models;
using Chat = RepairtrackS.Models.Chat;

namespace RepairtrackB.Backend
    {
    [ApiController]
    [Route ("api")]
    public class BeController : Controller
        {
        #region Injection and Constructor
        private readonly IConfiguration _config;
        private readonly BeIService _BeService;
        public BeController (IConfiguration config, BeIService BeService)
            {
            _config = config;
            _BeService = BeService;
            }
        #endregion
        #region Login
        [HttpPost ("LoginStore")]
        public async Task<Store> LoginStoreAsync ([FromBody] Store store)
            {
            var result = await _BeService.LoginStoreAsync (store);
            return result;
            }
        [HttpPost ("LoginRepairman")]
        public async Task<bool> LoginRepairmanAsync ([FromBody] Repairman repairman)
            {
            var result = await _BeService.LoginRepairmanAsync (repairman);
            return result;
            }
        [HttpPost ("CheckPerson")]
        public async Task<Person> CheckPersonAsync ([FromBody] string mobileNumber)
            {
            var result = await _BeService.CheckPersonAsync (mobileNumber);
            return result;
            }
        [HttpPost ("LoginCustomer")]
        public async Task<Person> LoginCustomerAsync ([FromBody] Person person)
            {
            var result = await _BeService.LoginCustomerAsync (person);
            return result;
            }
        #endregion
        #region Carrier
        [HttpPost ("Read_Carriers")]
        public async Task<List<Carrier>> Read_CarriersAsync ()
            {
            var result = await _BeService.Read_CarriersAsync ();
            return result;
            }
        #endregion
        #region Store
        [HttpPost ("Create_Store")]
        public async Task<bool> Create_StoreAsync ([FromBody] Store store)
            {
            var result = await _BeService.Create_StoreAsync (store);
            return result;
            }
        [HttpPost ("Read_Stores")]
        public async Task<List<Store>> Read_StoresAsync ([FromBody] int carrierId)
            {
            var result = await _BeService.Read_StoresAsync (carrierId);
            return result;
            }
        [HttpPost ("Read_Store")]
        public async Task<Store> Read_StoreAsync ([FromBody] int storeId)
            {
            var result = await _BeService.Read_StoreAsync (storeId);
            return result;
            }
        [HttpPost ("Update_Store")]
        public async Task<bool> Update_StoreAsync ([FromBody] Store store)
            {
            var result = await _BeService.Update_StoreAsync (store);
            return result;
            }
        [HttpPost ("Delete_Store")]
        public async Task<bool> Delete_StoreAsync ([FromBody] int storeId)
            {
            var result = await _BeService.Delete_StoreAsync (storeId);
            return result;
            }
        #endregion
        #region Repairman
        [HttpPost ("Create_StoreRepairman")]
        public async Task<bool> Create_StoreRepairmanAsync ([FromBody] Repairman repairman)
            {
            var result = await _BeService.Create_StoreRepairmanAsync (repairman);
            return result;
            }
        [HttpPost ("Read_RepairmanInfo")]
        public async Task<Repairman> Read_RepairmanInfoAsync ([FromBody] int repairmanId)
            {
            var result = await _BeService.Read_RepairmanInfoAsync (repairmanId);
            return result;
            }
        [HttpPost ("Read_RepairmenOfStore")]
        public async Task<List<Repairman>> Read_RepairmenOfStoreAsync ([FromBody] int storeId)
            {
            var result = await _BeService.Read_RepairmenOfStoreAsync (storeId);
            return result;
            }
        [HttpPost ("Check_RepairmanExists")]
        public async Task<Repairman> Check_RepairmanExistsAsync ([FromBody] Repairman rep)
            {
            var result = await _BeService.Check_RepairmanExistsAsync (rep);
            return result;
            }
        [HttpPost ("Update_StoreRepairman")]
        public async Task<bool> Update_StoeRepairmanAsync ([FromBody] Repairman rep)
            {
            var result = await _BeService.Update_StoreRepairmanAsync (rep);
            return result;
            }
        [HttpPost ("Delete_StoreRepairman")]
        public async Task<bool> Delete_StoreRepairmanAsync ([FromBody] int repairmanId)
            {
            var result = await _BeService.Delete_StoreRepairmanAsync (repairmanId);
            return result;
            }
        #endregion
        #region Person
        [HttpPost ("Create_Person")]
        public async Task<bool> Create_PersonAsync ([FromBody] Person person)
            {
            var result = await _BeService.Create_PersonAsync (person);
            return result;
            }
        [HttpPost ("Read_Customers")]
        public async Task<List<Person>> Read_CustomersAsync ([FromBody] int id)
            {
            var result = await _BeService.Read_CustomersAsync (id);
            return result;
            }
        [HttpPost ("Update_Person")]
        public async Task<bool> Update_PersonAsync ([FromBody] Person person)
            {
            var result = await _BeService.Update_PersonAsync (person);
            return result;
            }
        [HttpPost ("Delete_Person")]
        public async Task<bool> Delete_PersonAsync ([FromBody] int personId)
            {
            var result = await _BeService.Delete_PersonAsync (personId);
            return result;
            }
        #endregion
        #region DeviceType
        [HttpPost ("Create_DeviceType")]
        public async Task<bool> Create_DeviceTypeAsync ([FromBody] string deviceTypeName)
            {
            var result = await _BeService.Create_DeviceTypeAsync (deviceTypeName);
            return result;
            }
        [HttpPost ("Read_DeviceTypes")]
        public async Task<List<DeviceType>> Read_DeviceTypesAsync ([FromBody] int carrierId)
            {
            var result = await _BeService.Read_DeviceTypesAsync (carrierId);
            return result;
            }
        [HttpPost ("Update_DeviceType")]
        public async Task<bool> Update_DeviceTypeAsync ([FromBody] DeviceType deviceType)
            {
            var result = await _BeService.Update_DeviceTypeAsync (deviceType);
            return result;
            }
        [HttpPost ("Delete_DeviceType")]
        public async Task<bool> Delete_DeviceTypeAsync ([FromBody] int deviceTypeId)
            {
            var result = await _BeService.Delete_DeviceTypeAsync (deviceTypeId);
            return result;
            }
        #endregion
        #region Brand
        [HttpPost ("Create_Brand")]
        public async Task<bool> Create_BrandAsync ([FromBody] string deviceBrandName)
            {
            var result = await _BeService.Create_BrandAsync (deviceBrandName);
            return result;
            }
        [HttpPost ("Read_Brands")]
        public async Task<List<DeviceBrand>> Read_BrandsAsync ([FromBody] int carrierId)
            {
            var result = await _BeService.Read_BrandsAsync (carrierId);
            return result;
            }
        [HttpPost ("Update_DeviceBrand")]
        public async Task<bool> Update_DeviceBrandAsync ([FromBody] DeviceBrand deviceBrand)
            {
            var result = await _BeService.Update_DeviceBrandAsync (deviceBrand);
            return result;
            }
        [HttpPost ("Delete_DeviceBrand")]
        public async Task<bool> Delete_DeviceBrandAsync ([FromBody] int deviceBrandId)
            {
            var result = await _BeService.Delete_DeviceBrandAsync (deviceBrandId);
            return result;
            }
        #endregion
        #region Order
        [HttpPost ("Create_Order")]
        public async Task<bool> Create_OrderAsync ([FromBody] Order order)
            {
            var result = await _BeService.Create_OrderAsync (order);
            return result;
            }
        [HttpPost ("Read_Orders")]
        public async Task<List<Order>> Read_OrdersAsync ([FromBody] int id, [FromQuery] string mode)
            {
            var result = await _BeService.Read_OrdersAsync (id, mode);
            return result;
            }
        [HttpPost ("Read_Order")]
        public async Task<Order> Read_OrderAsync ([FromBody] int orderId)
            {
            var result = await _BeService.Read_OrderAsync (orderId);
            return result;
            }
        [HttpPost ("Update_Order")]
        public async Task<bool> Update_OrderAsync ([FromBody] Order order)
            {
            var result = await _BeService.Update_OrderAsync (order);
            return result;
            }
        [HttpPost ("Delete_Order")]
        public async Task<bool> Delete_OrderAsync ([FromBody] int orderId)
            {
            var result = await _BeService.Delete_OrderAsync (orderId);
            return result;
            }
        #endregion
        #region Stata
        [HttpPost ("Read_StatusTemplates")]
        public async Task<List<string>> Read_StatusTemplatesAsync ()
            {
            var result = await _BeService.Read_StatusTemplatesAsync ();
            return result;
            }
        [HttpPost ("Create_Status")]
        public async Task<bool> Create_StatusAsync ([FromBody] Status status)
            {
            var result = await _BeService.Create_StatusAsync (status);
            return result;
            }
        [HttpPost ("Read_Stata")]
        public async Task<List<Status>> Read_StataAsync ([FromBody] int id, [FromQuery] string mode)
            {
            var result = await _BeService.Read_StataAsync (id, mode);
            return result;
            }
        [HttpPost ("Update_Status")]
        public async Task<bool> Update_StatusAsync ([FromBody] Status status)
            {
            var result = await _BeService.Update_StatusAsync (status);
            return result;
            }
        [HttpPost ("Delete_Status")]
        public async Task<bool> Delete_StatusAsync ([FromBody] int statusId)
            {
            var result = await _BeService.Delete_StatusAsync (statusId);
            return result;
            }
        #endregion
        #region Chat
        [HttpPost ("Create_Chat")]
        public async Task<bool> Create_ChatAsync ([FromBody] Chat chat)
            {
            var result = await _BeService.Create_ChatAsync (chat);
            return result;
            }
        [HttpPost ("Read_Chats")]
        public async Task<List<Chat>> Read_ChatsAsync ([FromBody] int id, [FromQuery] string mode)
            {
            var result = await _BeService.Read_ChatsAsync (id, mode);
            return result;
            }
        [HttpPost ("Update_Chat")]
        public async Task<bool> Update_ChatAsync ([FromBody] Chat chat)
            {
            var result = await _BeService.Update_ChatAsync (chat);
            return result;
            }
        [HttpPost ("Delete_Chat")]
        public async Task<bool> Delete_ChatAsync ([FromBody] int chatId)
            {
            var result = await _BeService.Delete_ChatAsync (chatId);
            return result;
            }
        #endregion
        #region City
        [HttpPost ("Read_Cities")]
        public async Task<List<City>> Read_CitiesAsync ()
            {
            var result = await _BeService.Read_CitiesAsync ();
            return result;
            }
        #endregion
        }
    }
