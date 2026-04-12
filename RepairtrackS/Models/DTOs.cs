using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace RepairtrackS.Models
    {
    public class Carrier
        {
        public int CarrierId { get; set; }
        public string CarrierName { get; set; }
        }
    public class Store
        {
        public int StoreId { get; set; } = 0;
        public int CarrierId { get; set; } = 0;
        public int CityId { get; set; } = 0;
        public string StoreName { get; set; } = "";
        public string StoreUserName { get; set; } = "";
        public string StorePassword { get; set; } = "";
        public string StorePhoneNumber { get; set; } = "";
        public string StoreAddress { get; set; } = "";
        public string StoreWorkingTime { get; set; } = "";
        public string StoreAds1 { get; set; } = "";
        public string StoreAds2 { get; set; } = "";
        public int StoreRating { get; set; } = 0;
        public int StoreTags { get; set; } = 0; //1:IsActive
        public List<Repairman> Repairmen { get; set; } = new List<Repairman> ();
        }
    public class Repairman
        {
        public int RepairmanId { get; set; }
        public int StoreId { get; set; }
        public int PersonId { get; set; }
        public int RepairmanTags { get; set; } //1:IsActive 2:IsDeletedByTags
        public string StoreName { get; set; } //info of store in which the repairman work
        public string PersonName { get; set; } //info of person that repairman is!
        public Int64 Username { get; set; }   //info of person that repairman is!
        public List<Order> lstOrders { get; set; } = new List<Order> ();
        }
    public class Person
        {
        public int PersonId { get; set; } = 0;
        [Required (ErrorMessage = "Name is required")]
        public string PersonName { get; set; } = "";
        [Required (ErrorMessage = "Mobile is required")]
        public Int64 PersonMobile { get; set; } = 0;
        [Required (ErrorMessage = "Password is required")]
        public int PersonPassword { get; set; } = 0;
        public string PersonEmail { get; set; } = "";
        public string PersonAddress { get; set; } = "";
        public List<Order> lstOrders { get; set; } = new List<Order> ();
        }
    public class Order
        {
        public int OrderId { get; set; } = 0;
        public string OrderDateTime { get; set; } = "";
        public int RepairmanId { get; set; } = 0;
        public int CustomerId { get; set; } = 0;
        public int DeviceTypeId { get; set; } = 0;
        public int DeviceBrandId { get; set; } = 0;
        public string OrderDetail { get; set; } = "";
        public int OrderTags { get; set; } = 0; //1:IsActive 2:IsUrgent 4:UnderRepair 8:Repaired 16:IsCancelled 32:IsDeleted 
        public string DeviceTypeName { get; set; } = "";
        public string DeviceBrandName { get; set; } = "";
        public string RepairmanName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public Int64 CustomerMobile { get; set; } = 0;
        public string StoreName { get; set; } = "";
        public List<Status> Stata { get; set; } = new List<Status> ();
        public List<Chat> Chats { get; set; } = new List<Chat> ();
        }
    public class Status
        {
        public int StatusId { get; set; } = 0;
        public string StatusDateTime { get; set; } = "";
        public int OrderId { get; set; } = 0;
        public string StatusText { get; set; } = "";
        }
    public class Chat
        {
        public int ChatId { get; set; } = 0;
        public int OrderId { get; set; } = 0;
        public string ChatDateTime { get; set; } = "";
        public int ChatSenderId { get; set; } = 0;
        public string ChatSenderName { get; set; } = "";
        public string ChatText { get; set; } = "";
        public int ChatTags { get; set; } = 0; //1:IsRtl 2:FromCustomer 4:IsEdited  8:IsDeleted
        }
    public class DeviceType
        {
        public int DeviceTypeId { get; set; } = 0;
        public int CarrierId { get; set; } = 0;
        public string DeviceTypeName { get; set; } = "";
        }
    public class DeviceBrand
        {
        public int DeviceBrandId { get; set; } = 0;
        public int CarrierId { get; set; } = 0;
        public string DeviceBrandName { get; set; } = "";
        }
    public class City
        {
        public int CityId { get; set; } = 0;
        public string CityName { get; set; } = "";
        public string ProvinceName { get; set; } = "";
        }
    }
