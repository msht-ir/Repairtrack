using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace TasktrackS.Models
    {
    public class Project
        {
        public int ProjectId { get; set; } = 0;
        public string? ProjectName { get; set; } = "";
        public string? ProjectUrl { get; set; } = "";
        public string? ProjectCredentials { get; set; } = "";
        public string? ProjectNotes { get; set; } = "";
        public int? ProjectTags { get; set; } = 1;   //1:IsActive?
        public List<Order> lstOrders { get; set; } = new List<Order> ();
        }
    public class Person
        {
        public int PersonId { get; set; } = 0;
        [Required (ErrorMessage = "Name is required")]
        public string PersonName { get; set; } = "";
        [Required (ErrorMessage = "Mobile is required")]
        public string PersonUsername { get; set; } = "";
        [Required (ErrorMessage = "Password is required")]
        public string PersonPassword { get; set; } = "";
        public string PersonEmail { get; set; } = "";
        public string PersonContact { get; set; } = "";
        public int PersonTags { get; set; } = 0; // 1:IsActive? 2:{ F:Expert T:Admin }
        public List<Order> lstOrders { get; set; } = new List<Order> ();
        }
    public class Order
        {
        public int OrderId { get; set; } = 0;
        public int ProjectId { get; set; } = 0;
        public string OrderName { get; set; } = "";
        public string OrderDetail { get; set; } = "";
        public int AdminId { get; set; } = 0;
        public int ExpertId { get; set; } = 0;
        public int SupervisorId { get; set; } = 0;
        public string DateTimeCreated { get; set; } = "";
        public string DateTimeFinished { get; set; } = "";
        public string SolutionDetail { get; set; } = "";
        public int OrderTags { get; set; } = 0; // 1:IsActive? 2:IsUrgent? 4:IsHeavy? 8:NeedCriticalTest?
        public string AdminName { get; set; } = "";
        public string SupervisorName { get; set; } = "";
        public string ExpertName { get; set; } = "";
        public string ProjectName { get; set; } = "";
        public Project Project { get; set; } = new Project ();
        public List<OrderStatus> OrderStata { get; set; } = new List<OrderStatus> ();
        public List<Note> Notes { get; set; } = new List<Note> ();
        }
    public class Status
        {
        public int StatusId { get; set; } = 0;
        public string StatusText { get; set; } = ""; //1:Inspecting 2:Coding 3:WaitingForInfo 4:Testing 5:WaitingForSupervisor 6:ApprovedBySupervisor
        public int StatusZOrder { get; set; } = 0;
        public int StatusTags { get; set; } = 0;
        }
    public class OrderStatus
        {
        public int OrderStatusId { get; set; } = 0;
        public int OrderId { get; set; } = 0;
        public int StatusId { get; set; } = 0;
        public string OrderStatusDateTime { get; set; } = "";
        public string StatusText { get; set; } = "";
        }
    public class Note
        {
        public int NoteId { get; set; } = 0;
        public int NoteCreatorId { get; set; } = 0;
        public string NoteType { get; set; } = "";  // {PRJ ADM SUP EXP ORD}
        public int NoteParentId { get; set; } = 0;
        public string NoteDateTime { get; set; } = "";
        public string NoteText { get; set; } = "";
        public int NoteTags { get; set; } = 0; //1:Rtl? 2:Imp? 4:Documentation? 8:Classified?  16:IsEditted?
        //wrapper properties for each flag
        public bool IsRtl
            {
            get => (NoteTags & 1) == 1;
            set
                {
                if (value)
                    NoteTags |= 1;
                else
                    NoteTags &= ~1;
                }
            }
        public string NoteCreatorName { get; set; } = "";
        }
    }
