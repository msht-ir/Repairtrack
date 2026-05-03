namespace TasktrackS.Models
    {
    public class AppState
        {
        public AppState ()
            {
            Console.WriteLine ("... AppState instance created ...");
            }
        public event Action? OnChange;
        //App
        public string? User { get; private set; } = "-"; // { admin, expert, supervisor }
        public void SetUser (string _User) { User = _User; OnChange?.Invoke (); }
        public int? UserId { get; private set; }
        public void SetUserId (int _UserId) { UserId = _UserId; OnChange?.Invoke (); }
        public bool LoginStatus { get; private set; } = false;
        public void SetLoginStatus (bool _LoginStatus) { LoginStatus = _LoginStatus; OnChange?.Invoke (); }
        public string? Cmd { get; private set; }
        public void SetCmd (string _Cmd) { Cmd = _Cmd; OnChange?.Invoke (); }
        public string? ReturnPage { get; private set; }
        public void SetReturnPage (string _ReturnPage) { ReturnPage = _ReturnPage; OnChange?.Invoke (); }
        //Temp Ids
        public int? AdminId { get; private set; }
        public void SetAdminId (int _AdminId) { AdminId = _AdminId; OnChange?.Invoke (); }
        public int? SupervisorId { get; private set; }
        public void SetSupervisorId (int _SupervisorId) { SupervisorId = _SupervisorId; OnChange?.Invoke (); }
        public int? ExpertId { get; private set; }
        public void SetExpertId (int _ExpertId) { ExpertId = _ExpertId; OnChange?.Invoke (); }
        //Project
        public int? ProjectId { get; private set; }
        public void SetProjectId (int _ProjectId) { ProjectId = _ProjectId; OnChange?.Invoke (); }
        public string? ProjectName { get; private set; }
        public void SetProjectName (string _ProjectName) { ProjectName = _ProjectName; OnChange?.Invoke (); }
        //Person
        public int? PersonId { get; private set; }
        public void SetPersonId (int _PersonId) { PersonId = _PersonId; OnChange?.Invoke (); }
        public string? PersonName { get; private set; }
        public void SetPersonName (string _PersonName) { PersonName = _PersonName; OnChange?.Invoke (); }
        public string? PersonUsername { get; private set; }
        public void SetPersonUsername (string _PersonUsername) { PersonUsername = _PersonUsername; OnChange?.Invoke (); }
        public int? PersonPassword { get; private set; }
        public void SetPersonPassword (int _PersonPassword) { PersonPassword = _PersonPassword; OnChange?.Invoke (); }
        //Order
        public int? OrderId { get; private set; }
        public void SetOrderId (int _OrderId) { OrderId = _OrderId; OnChange?.Invoke (); }
        public string? OrderName { get; private set; }
        public void SetOrderName (string _OrderName) { OrderName = _OrderName; OnChange?.Invoke (); }
        //Status, orderStatus
        public int? StatusId { get; private set; }
        public void SetStatusId (int _StatusId) { StatusId = _StatusId; OnChange?.Invoke (); }
        public int? OrderStatusId { get; private set; }
        public void SetOrderStatusId (int _OrderStatusId) { OrderStatusId = _OrderStatusId; OnChange?.Invoke (); }
        //Note
        public int? NoteId { get; private set; }
        public void SetNoteId (int _NoteId) { NoteId = _NoteId; OnChange?.Invoke (); }
        }
    }
