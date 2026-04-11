using RepairtrackS.Models;

namespace RepairtrackB.Services2Backend
    {
    public interface BeIService
        {
        # region Login
        Task<Store> LoginStoreAsync (Store store);
        Task<bool> LoginRepairmanAsync (Repairman repairman);
        Task<Person> CheckPersonAsync (string mobileNumber);
        Task<Person> LoginCustomerAsync (Person person);
        #endregion
        #region Carrier
        Task<List<Carrier>> Read_CarriersAsync ();
        #endregion
        #region Store
        Task<bool> Create_StoreAsync (Store store);
        Task<List<Store>> Read_StoresAsync (int carrierId);
        Task<Store> Read_StoreAsync (int storeId);
        Task<bool> Update_StoreAsync (Store store);
        Task<bool> Delete_StoreAsync (int storeId);
        #endregion
        #region Repairman
        Task<bool> Create_StoreRepairmanAsync (Repairman repairman);
        Task<Repairman> Read_RepairmanInfoAsync (int repairmanId);
        Task<List<Repairman>> Read_RepairmenOfStoreAsync (int storeId);
        Task<Repairman> Check_RepairmanExistsAsync (Repairman rep);
        Task<bool> Update_StoreRepairmanAsync (Repairman repairman);
        Task<bool> Delete_StoreRepairmanAsync (int repairmanId);
        #endregion
        #region Person
        Task<bool> Create_PersonAsync (Person person);
        Task<List<Person>> Read_CustomersAsync (int id);
        Task<bool> Update_PersonAsync (Person person);
        Task<bool> Delete_PersonAsync (int personId);
        #endregion
        #region DeviceType
        Task<bool> Create_DeviceTypeAsync (string deviceTypeName);
        Task<List<DeviceType>> Read_DeviceTypesAsync (int carrierId);
        Task<bool> Update_DeviceTypeAsync (DeviceType deviceType);
        Task<bool> Delete_DeviceTypeAsync (int deviceTypeId);
        #endregion
        #region Brand
        Task<bool> Create_BrandAsync (string deviceBrandName);
        Task<List<DeviceBrand>> Read_BrandsAsync (int carrierId);
        Task<bool> Update_DeviceBrandAsync (DeviceBrand deviceBrand);
        Task<bool> Delete_DeviceBrandAsync (int deviceBrandId);
        #endregion
        #region Order
        Task<bool> Create_OrderAsync (Order order);
        Task<List<Order>> Read_OrdersAsync (int id, string mode);
        Task<Order> Read_OrderAsync (int orderId);
        Task<bool> Update_OrderAsync (Order order);
        Task<bool> Delete_OrderAsync (int orderId);
        #endregion
        #region Stata
        Task<List<string>> Read_StatusTemplatesAsync ();
        Task<bool> Create_StatusAsync (Status status);
        Task<List<Status>> Read_StataAsync (int id, string mode);
        Task<bool> Update_StatusAsync (Status status);
        Task<bool> Delete_StatusAsync (int statusId);
        #endregion
        #region Chat
        Task<bool> Create_ChatAsync (Chat chat);
        Task<List<Chat>> Read_ChatsAsync (int id, string mode);
        Task<bool> Update_ChatAsync (Chat chat);
        Task<bool> Delete_ChatAsync (int chatId);
        #endregion
        #region City
        Task<List<City>> Read_CitiesAsync ();
        #endregion
        }
    }
