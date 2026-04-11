namespace RepairtrackS.Models
    {
    public class AppState
        {
        public AppState ()
            {
            Console.WriteLine ("... AppState instance created ...");
            }
        public event Action? OnChange;

        public string? User { get; private set; } = "customer"; //store - repairman - customer
        public void SetUser (string _User) { User = _User; OnChange?.Invoke (); }
        public string? Message { get; private set; }
        public void SetMessage (string _Message) { Message = _Message; OnChange?.Invoke (); }
        public string? Cmd { get; private set; }
        public void SetCmd (string _Cmd) { Cmd = _Cmd; OnChange?.Invoke (); }
        public string? ReturnPage { get; private set; }
        public void SetReturnPage (string _ReturnPage) { ReturnPage = _ReturnPage; OnChange?.Invoke (); }
        public string? LoginStatus { get; private set; }
        public void SetLoginStatus (string _LoginStatus) { LoginStatus = _LoginStatus; OnChange?.Invoke (); }
        public int? CarrierId { get; private set; }
        public void SetCarrierId (int _CarrierId) { CarrierId = _CarrierId; OnChange?.Invoke (); }
        public string? CarrierName { get; private set; }
        public void SetCarrierName (string _CarrierName) { CarrierName = _CarrierName; OnChange?.Invoke (); }
        public int? StoreId { get; private set; }
        public void SetStoreId (int _StoreId) { StoreId = _StoreId; OnChange?.Invoke (); }
        public string? StoreName { get; private set; }
        public void SetStoreName (string _StoreName) { StoreName = _StoreName; OnChange?.Invoke (); }
        public int? PersonId { get; private set; }
        public void SetPersonId (int _PersonId) { PersonId = _PersonId; OnChange?.Invoke (); }
        public string? PersonName { get; private set; }
        public void SetPersonName (string _PersonName) { PersonName = _PersonName; OnChange?.Invoke (); }
        public string? PersonUsername { get; private set; }
        public void SetPersonUsername (string _PersonUsername) { PersonUsername = _PersonUsername; OnChange?.Invoke (); }
        public string? PersonPassword { get; private set; }
        public void SetPersonPassword (string _PersonPassword) { PersonPassword = _PersonPassword; OnChange?.Invoke (); }
        public string? PersonMobile { get; private set; }
        public void SetPersonMobile (string _PersonMobile) { PersonMobile = _PersonMobile; OnChange?.Invoke (); }
        public int? RepairmanId { get; private set; }
        public void SetRepairmanId (int _RepairmanId) { RepairmanId = _RepairmanId; OnChange?.Invoke (); }
        public string? RepairmanName { get; private set; }
        public void SetRepairmanName (string _RepairmanName) { RepairmanName = _RepairmanName; OnChange?.Invoke (); }
        public int? OrderId { get; private set; }
        public void SetOrderId (int _OrderId) { OrderId = _OrderId; OnChange?.Invoke (); }

        }
    }
