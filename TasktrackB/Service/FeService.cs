using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using TasktrackS.Models;
using static OpenCvSharp.Stitcher;
using Status = TasktrackS.Models.Status;

namespace TasktrackB.Service
    {
    public class FeService
        {
        private readonly HttpClient _http;
        public FeService (HttpClient http)
            {
            _http = http;
            }
        #region Person
        public async Task<Person> LoginAsync (Person person)
            {
            var response = await _http.PostAsJsonAsync ("api/Login", person);
            if (response.IsSuccessStatusCode)
                {
                Person? _person = await response.Content.ReadFromJsonAsync<Person> ();
                return _person ?? new Person ();
                }
            else
                {
                return new Person ();
                }
            }
        public async Task<bool> Create_PersonAsync (Person person)
            {
            var response = await _http.PostAsJsonAsync ("api/Create_Person", person);
            if (response.IsSuccessStatusCode)
                {
                Person? _person = await response.Content.ReadFromJsonAsync<Person> ();
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<List<Person>> Read_PersonsAsync (string mode, int id)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Persons?mode={mode}", id);
            if (response.IsSuccessStatusCode)
                {
                List<Person>? _lstPersons = await response.Content.ReadFromJsonAsync<List<Person>> ();
                return _lstPersons ?? new List<Person> ();
                }
            else
                {
                return new List<Person> ();
                }
            }
        public async Task<bool> Update_PersonAsync (Person person)
            {
            var response = await _http.PostAsJsonAsync ($"api/Update_Person", person);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<bool> Delete_PersonAsync (int personId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Delete_Person", personId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        #endregion
        #region Project
        public async Task<bool> Create_ProjectAsync (Project project)
            {
            var response = await _http.PostAsJsonAsync ($"api/Create_Project", project);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<List<Project>> Read_ProjectsAsync ()
            {
            var response = await _http.PostAsync ($"api/Read_Projects",null);
            if (response.IsSuccessStatusCode)
                {
                List<Project>? _lstProjects = await response.Content.ReadFromJsonAsync<List<Project>> ();
                return _lstProjects ?? new List<Project> ();
                }
            else
                {
                return new List<Project> ();
                }
            }
        public async Task<Project> Read_ProjectAsync (int projectId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Project", projectId);
            if (response.IsSuccessStatusCode)
                {
                Project? _project = await response.Content.ReadFromJsonAsync<Project> ();
                return _project ?? new Project ();
                }
            else
                {
                return new Project ();
                }
            }
        public async Task<bool> Update_ProjectAsync (Project project)
            {
            var response = await _http.PostAsJsonAsync ($"api/Update_Project", project);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<bool> Delete_ProjectAsync (int projectId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Delete_Project", projectId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        #endregion
        #region Order
        public async Task<bool> Create_OrderAsync (Order order)
            {
            var response = await _http.PostAsJsonAsync ($"api/Create_Order", order);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<List<Order>> Read_OrdersAsync (string mode, int id)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Orders?mode={mode}", id);
            if (response.IsSuccessStatusCode)
                {
                List<Order>? _lstOrders = await response.Content.ReadFromJsonAsync<List<Order>> ();
                return _lstOrders ?? new List<Order> ();
                }
            else
                {
                return new List<Order> ();
                }
            }
        public async Task<bool> Update_OrderAsync (Order order)
            {
            var response = await _http.PostAsJsonAsync ($"api/Update_Order", order);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<bool> Update_OrderTagsAsync (int orderId, int orderTags)
            {
            var response = await _http.PostAsJsonAsync ($"api/Update_OrderTags?orderTags={orderTags}", orderId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<bool> Delete_OrderAsync (int orderId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Delete_Order", orderId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        #endregion
        #region OrderStata
        public async Task<List<Status>> Read_StataAsync ()
            {
            var response = await _http.PostAsync ($"api/Read_stata", null);
            if (response.IsSuccessStatusCode)
                {
                List<Status>? _lstStata = await response.Content.ReadFromJsonAsync<List<Status>> ();
                return _lstStata ?? new List<Status> ();
                }
            else
                {
                return new List<Status> ();
                }
            }
        public async Task<bool> Create_OrderStatusAsync (OrderStatus orderStatus)
            {
            var response = await _http.PostAsJsonAsync ($"api/Create_OrderStatus", orderStatus);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<List<OrderStatus>> Read_OrderStataAsync (int orderId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_OrderStata", orderId);
            if (response.IsSuccessStatusCode)
                {
                List<OrderStatus>? _lstOrderStata = await response.Content.ReadFromJsonAsync<List<OrderStatus>> ();
                return _lstOrderStata ?? new List<OrderStatus> ();
                }
            else
                {
                return new List<OrderStatus> ();
                }
            }
        public async Task<bool> Delete_OrderStaus (int orderStatusId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Delete_OrderStatus", orderStatusId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        #endregion
        #region Note
        public async Task<bool> Create_NoteAsync (Note note)
            {
            var response = await _http.PostAsJsonAsync ($"api/Create_Note", note);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<List<Note>> Read_NotesAsync (string type, int id)
            {
            var response = await _http.PostAsJsonAsync ($"api/Read_Notes?type={type}", id);
            if (response.IsSuccessStatusCode)
                {
                List<Note>? _lstNotes = await response.Content.ReadFromJsonAsync<List<Note>> ();
                return _lstNotes ?? new List<Note> ();
                }
            else
                {
                return new List<Note> ();
                }
            }
        public async Task<bool> Update_NoteAsync (Note note)
            {
            var response = await _http.PostAsJsonAsync ($"api/Update_Note", note);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        public async Task<bool> Delete_NoteAsync (int noteId)
            {
            var response = await _http.PostAsJsonAsync ($"api/Delete_Note", noteId);
            if (response.IsSuccessStatusCode)
                {
                return true;
                }
            else
                {
                return false;
                }
            }
        #endregion










        }
    }
