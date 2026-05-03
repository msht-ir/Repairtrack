using TasktrackS.Models;

namespace TasktrackB.Services2Backend
    {
    public interface BeIService
        {
        # region Person
        Task<bool> Create_PersonAsync (Person person);
        Task<List<Person>> Read_PersonsAsync (string mode, int id);
        Task<bool> Update_PersonAsync (Person person);
        Task<bool> Delete_PersonAsync (int personId);
        Task<Person> LoginAsync (Person person);
        #endregion
        #region Projects
        Task<bool> Create_ProjectAsync (Project project);
        Task<List<Project>> Read_ProjectsAsync ();
        Task<Project> Read_ProjectAsync (int projectId);
        Task<bool> Update_ProjectAsync (Project project);
        Task<bool> Delete_ProjectAsync (int projectId);
        #endregion
        #region Task
        Task<bool> Create_OrderAsync (Order order);
        Task<List<Order>> Read_OrdersAsync (string mode, int id);
        Task<bool> Update_OrderAsync (Order order);
        Task<bool> Update_OrderTagsAsync (int orderId, int orderTags);
        Task<bool> Delete_OrderAsync (int orderId);
        #endregion
        #region OrderStata
        Task<List<Status>> Read_StataAsync ();
        Task<bool> Create_OrderStatusAsync (OrderStatus orderStatus);
        Task<List<OrderStatus>> Read_OrderStataAsync (int orderId);
        Task<bool> Delete_OrderStatusAsync (int orderStatusId);
        #endregion
        #region Note
        Task<bool> Create_NoteAsync (Note note);
        Task<List<Note>> Read_NotesAsync (string type, int id);
        Task<bool> Update_NoteAsync (Note note);
        Task<bool> Delete_NoteAsync (int noteId);
        #endregion
        }
    }
