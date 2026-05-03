using Microsoft.AspNetCore.Mvc;
using TasktrackB.Services2Backend;
using TasktrackS.Models;

namespace TasktrackB.Backend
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
        #region Person
        [HttpPost ("Create_Person")]
        public async Task<bool> Create_PersonAsync ([FromBody] Person person)
            {
            var result = await _BeService.Create_PersonAsync (person);
            return result;
            }
        [HttpPost ("Read_Persons")]
        public async Task<List<Person>> Read_PersonsAsync ([FromQuery] string mode, [FromBody] int id)
            {
            var result = await _BeService.Read_PersonsAsync (mode, id);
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
        [HttpPost ("Login")]
        public async Task<Person> LoginAsync ([FromBody] Person person)
            {
            var result = await _BeService.LoginAsync (person);
            return result;
            }
        #endregion
        #region Project
        [HttpPost ("Create_Project")]
        public async Task<bool> Create_ProjectAsync ([FromBody] Project project)
            {
            var result = await _BeService.Create_ProjectAsync (project);
            return result;
            }
        [HttpPost ("Read_Projects")]
        public async Task<List<Project>> Read_ProjectsAsync ()
            {
            var result = await _BeService.Read_ProjectsAsync ();
            return result;
            }
        [HttpPost ("Read_Project")]
        public async Task<Project> Read_ProjectAsync ([FromBody] int projectId)
            {
            var result = await _BeService.Read_ProjectAsync (projectId);
            return result;
            }
        [HttpPost ("Update_Project")]
        public async Task<bool> Update_ProjectAsync ([FromBody] Project project)
            {
            var result = await _BeService.Update_ProjectAsync (project);
            return result;
            }
        [HttpPost ("Delete_Project")]
        public async Task<bool> Delete_ProjectAsync ([FromBody] int projectId)
            {
            var result = await _BeService.Delete_ProjectAsync (projectId);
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
        public async Task<List<Order>> Read_OrdersAsync ([FromQuery] string mode, [FromBody] int id)
            {
            var result = await _BeService.Read_OrdersAsync (mode,id);
            return result;
            }
        [HttpPost ("Update_Order")]
        public async Task<bool> Update_OrderAsync ([FromBody] Order order)
            {
            var result = await _BeService.Update_OrderAsync (order);
            return result;
            }
        [HttpPost ("Update_OrderTags")]
        public async Task<bool> Update_OrderTagsAsync ([FromBody] int orderId, [FromQuery] int orderTags)
            {
            var result = await _BeService.Update_OrderTagsAsync (orderId, orderTags);
            return result;
            }
        [HttpPost ("Delete_Order")]
        public async Task<bool> Delete_OrderAsync ([FromBody] int orderId)
            {
            var result = await _BeService.Delete_OrderAsync (orderId);
            return result;
            }
        #endregion
        #region OrderStata
        [HttpPost ("Read_Stata")]
        public async Task<List<Status>> Read_StataAsync ()
            {
            var results= await _BeService.Read_StataAsync ();
            return results;
            }
        [HttpPost ("Create_OrderStatus")]
        public async Task<bool> Create_OrderStatusAsync ([FromBody] OrderStatus orderStatus)
            {
            var result = await _BeService.Create_OrderStatusAsync (orderStatus);
            return result;
            }
        [HttpPost ("Read_OrderStata")]
        public async Task<List<OrderStatus>> Read_OrderStataAsync ([FromBody] int orderId)
            {
            var result = await _BeService.Read_OrderStataAsync (orderId);
            return result;
            }
        [HttpPost ("Delete_OrderStatus")]
        public async Task<bool> Delete_OrderStaus ([FromBody] int orderStatusId)
            {
            var result = await _BeService.Delete_OrderStatusAsync (orderStatusId);
            return result;
            }
        #endregion
        #region Note
        [HttpPost ("Create_Note")]
        public async Task<bool> Create_NoteAsync ([FromBody] Note note)
            {
            var result = await _BeService.Create_NoteAsync (note);
            return result;
            }
        [HttpPost ("Read_Notes")]
         public async Task<List<Note>> Read_NotesAsync ([FromQuery] string type, [FromBody] int id)
            {
            var result = await _BeService.Read_NotesAsync (type, id);
            return result;
            }
        [HttpPost ("Update_Note")]
        public async Task<bool> Update_NoteAsync ([FromBody] Note note)
            {
            var result = await _BeService.Update_NoteAsync (note);
            return result;
            }
        [HttpPost ("Delete_Note")]
        public async Task<bool> Delete_NoteAsync ([FromBody] int noteId)
            {
            var result = await _BeService.Delete_NoteAsync(noteId);
            return result;
            }
        #endregion
        }
    }
