using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office.PowerPoint.Y2022.M08.Main;
using Microsoft.Data.SqlClient;
using TasktrackS.Models;
using Order = TasktrackS.Models.Order;

namespace TasktrackB.Services2Backend
    {
    public class BeService : BeIService
        {
        private readonly IConfiguration _config;
        public BeService (IConfiguration config) => _config = config;
        #region Person
        public async Task<bool> Create_PersonAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Persons (PersonName, PersonUsername, PersonPassword, PersonEmail, PersonContact, PersonTags)
                            VALUES (@personname, @PersonUsername, @personpassword, @personemail, @personaddress, @persontags)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personname", person.PersonName);
            cmd.Parameters.AddWithValue ("@PersonUsername", person.PersonUsername);
            cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
            cmd.Parameters.AddWithValue ("@personemail", person.PersonEmail);
            cmd.Parameters.AddWithValue ("@personcontact", person.PersonContact);
            cmd.Parameters.AddWithValue ("@persontags", person.PersonTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Person>> Read_PersonsAsync (string mode, int id)
            {
            //modes: admins, supervisors, oneExpert, allExperts, allPersons
            //personTags: Active, IsSupervisor, IsAdmin
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT PersonId, PersonName, PersonUsername, PersonPassword, PersonEmail, PersonContact, PersonTags
                           FROM Persons ";
            switch (mode)
                {
                case "admins":     { sql += " WHERE (Persontags & 3) = 3 ORDER BY PersonTags DESC, PersonName ASC;"; break; }
                case "experts":    { sql += " WHERE (PersonTags & 3) = 1 ORDER BY PersonTags DESC, PersonName ASC;"; break; }
                case "expert":     { sql += " WHERE PersonId = @personid ORDER BY PersonTags DESC, PersonName ASC;"; break; }
                case "persons":    { sql += " WHERE (PersonTags & 1) = 1 ORDER BY PersonTags DESC, PersonName ASC;"; break; }
                case "allpersons": { sql += " ORDER BY PersonTags ASC, PersonName ASC;"; break; }
                }
            using SqlConnection cnn = new (connString);
            List<Person> lstCustomers = new List<Person> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                lstCustomers.Add (new Person
                    {
                    PersonId = reader.GetInt32 (0),
                    PersonName = reader.GetString (1),
                    PersonUsername = reader.GetString (2),
                    PersonPassword = reader.GetString (3),
                    PersonEmail = reader.GetString (4),
                    PersonContact = reader.GetString (5),
                    PersonTags = reader.GetInt32 (6),
                    lstOrders = new List<Order> ()
                    });
                }
            return lstCustomers;
            }
        public async Task<bool> Update_PersonAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Persons (
                            PersonName=@personname
                            ,PersonUsername=@PersonUsername
                            ,PersonPassword=@personpassword
                            ,PersonEmail=@personemail
                            ,PersonContact=@personcontact
                            ,PersonTags=persontags
                            )
                            WHERE PersonId=@personid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personname", person.PersonName);
            cmd.Parameters.AddWithValue ("@PersonUsername", person.PersonUsername);
            cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
            cmd.Parameters.AddWithValue ("@personemail", person.PersonEmail);
            cmd.Parameters.AddWithValue ("@personcontact", person.PersonContact);
            cmd.Parameters.AddWithValue ("@persontags", person.PersonTags);
            cmd.Parameters.AddWithValue ("@personid", person.PersonId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_PersonAsync (int personId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"Update Persons SET PersonTags = (PersonTags & ~1) WHERE PersonId=@personid;";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@personid", personId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<Person> LoginAsync (Person person)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT PersonId, PersonName, PersonUsername, PersonPassword, Personemail, PersonContact, PersonTags FROM Persons " +
                " WHERE PersonUsername=@personusername AND PersonPassword=@personpassword AND  PersonId=@personid ";
            using SqlConnection cnn = new (connString);
            Person _person = new Person();
            try
                {
                await cnn.OpenAsync ();
                SqlCommand cmd = new (sql, cnn);
                cmd.Parameters.AddWithValue ("@personusername", person.PersonUsername);
                cmd.Parameters.AddWithValue ("@personpassword", person.PersonPassword);
                cmd.Parameters.AddWithValue ("@personid", person.PersonId);
                SqlDataReader reader = await cmd.ExecuteReaderAsync ();
                while (await reader.ReadAsync ())
                    {
                    if ((person.PersonUsername.ToLower () == reader.GetString (2).ToLower ()) && (person.PersonPassword == reader.GetString (3)))
                        {
                        _person.PersonId = reader.GetInt32 (0);
                        _person.PersonName = reader.GetString (1);
                        _person.PersonUsername = reader.GetString (2);
                        _person.PersonPassword = reader.GetString (3);
                        _person.PersonEmail = reader.GetString (4);
                        _person.PersonContact = reader.GetString (5);
                        _person.PersonTags = reader.GetInt32 (6);
                        }
                    }
                await cnn.CloseAsync ();
                if (_person.PersonId > 0)
                    {
                    return _person;
                    }
                else
                    {
                    return new Person();
                    }
                }
            catch (Exception ex)
                {
                Console.WriteLine ("BE --- Login error: " + ex.Message);
                cnn.Close ();
                return new Person();
                }
            }
        #endregion
        #region Project
        public async Task<bool> Create_ProjectAsync (Project project)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Projects (ProjectName, ProjectUrl, ProjectCredentials, ProjectNotes, ProjectTags)
                            VALUES (@projectname, @projecturl, @projectcredentials, @projectnotes,@projecttags)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectname", project.ProjectName);
            cmd.Parameters.AddWithValue ("@projecturl", project.ProjectUrl);
            cmd.Parameters.AddWithValue ("@projectcredentials", project.ProjectCredentials);
            cmd.Parameters.AddWithValue ("@projectnotes", project.ProjectNotes);
            cmd.Parameters.AddWithValue ("@projecttags", project.ProjectTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Project>> Read_ProjectsAsync ()
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT ProjectId, ProjectName, ProjectUrl, ProjectCredentials, ProjectNotes, ProjectTags 
                            FROM Projects 
                            WHERE (ProjectTags & 1) = 1 
                            ORDER BY ProjectName";
            using SqlConnection cnn = new (connString);
            List<Project> _lstProjects = new List<Project> ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstProjects.Add (new Project
                    {
                    ProjectId = reader.GetInt32 (0),
                    ProjectName = reader.GetString (1),
                    ProjectUrl = reader.GetString (2),
                    ProjectCredentials = reader.GetString (3),
                    ProjectNotes = reader.GetString (4),
                    ProjectTags = reader.GetInt32 (5),
                    });
                }
            return _lstProjects;
            }
        public async Task<Project> Read_ProjectAsync (int projectId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT ProjectId, ProjectName, ProjectUrl, ProjectCredentials, ProjectNotes, ProjectTags
                            FROM Projects 
                            WHERE ProjectId=@projectid";
            using SqlConnection cnn = new (connString);
            Project _project = new Project ();
            await cnn.OpenAsync ();
            SqlCommand cmd = new SqlCommand (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectid", projectId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _project.ProjectId = reader.GetInt32 (0);
                _project.ProjectName = reader.GetString (1);
                _project.ProjectUrl = reader.GetString (2);
                _project.ProjectCredentials = reader.GetString (3);
                _project.ProjectNotes = reader.GetString (4);
                _project.ProjectTags = reader.GetInt32 (5);
                }
            return _project;
            }
        public async Task<bool> Update_ProjectAsync (Project project)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Projects 
                            SET ProjectName=@projectname, ProjectUrl=@projecturl, ProjectCredentials=@projectcredentials, ProjectNotes=@projectnotes, ProjectTags=@projecttags
                            WHERE PojectId=@projectid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectname", project.ProjectName);
            cmd.Parameters.AddWithValue ("@projecturl", project.ProjectUrl);
            cmd.Parameters.AddWithValue ("@projectcredentials", project.ProjectCredentials);
            cmd.Parameters.AddWithValue ("@projectnotes", project.ProjectNotes);
            cmd.Parameters.AddWithValue ("@projecttags", project.ProjectTags);
            cmd.Parameters.AddWithValue ("@projectid", project.ProjectId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_ProjectAsync (int projectId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM Projects WHERE ProjectId=@projectid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectid", projectId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Order
        public async Task<bool> Create_OrderAsync (Order order)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Orders (
                            ProjectId
                            ,OrderName
                            ,OrderDetail
                            ,AdminId
                            ,ExpertId
                            ,SupervisorId
                            ,DateTimeCreated
                            ,SolutionDetail
                            ,orderTags
                            )
                        VALUES (
                            @projectid
                            ,@taskname
                            ,@taskdetail
                            ,@adminid
                            ,@expertid
                            ,@supervisorid
                            ,@datetimecreated
                            ,@solutiondetail
                            ,@orderTags)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectid", order.ProjectId);
            cmd.Parameters.AddWithValue ("@taskname", order.OrderName);
            cmd.Parameters.AddWithValue ("@taskdetail", order.OrderDetail);
            cmd.Parameters.AddWithValue ("@adminid", order.AdminId);
            cmd.Parameters.AddWithValue ("@expertid", order.ExpertId);
            cmd.Parameters.AddWithValue ("@supervisorid", order.SupervisorId);
            cmd.Parameters.AddWithValue ("@datetimecreated", order.DateTimeCreated);
            cmd.Parameters.AddWithValue ("@solutiondetail", order.SolutionDetail);
            cmd.Parameters.AddWithValue ("@orderTags", order.OrderTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Order>> Read_OrdersAsync (string mode, int id)
            {
            try
                {
                string? connString = _config.GetConnectionString ("cnni");
                string sql = @"SELECT 
                                o.orderId, o.ProjectId, o.OrderName, o.OrderDetail, o.AdminId, o.ExpertId, o.SupervisorId, o.DateTimeCreated, o.DateTimeFinished, o.SolutionDetail, o.orderTags
                                ,p1.PersonName AdminName, p2.PersonName SupervisorName, p3.PersonName ExpertName, proj.ProjectName
                                FROM Orders o
                                INNER JOIN Projects proj ON o.ProjectId=proj.ProjectId
                                INNER JOIN Persons p1 ON o.AdminId=p1.PersonId
                                INNER JOIN Persons p2 ON o.SupervisorId=p2.PersonId
                                INNER JOIN Persons p3 ON o.ExpertId=p3.PersonId ";
                switch (mode)
                    {
                    case "admin":      { sql += "WHERE o.AdminId=@id AND (o.OrderTags & 1) = 1 ORDER BY o.DateTimeCreated DESC"; break; }
                    case "adminall":   { sql += "WHERE o.AdminId=@id ORDER BY o.DateTimeCreated DESC"; break; }
                    case "expert":     { sql += "WHERE (o.ExpertId=@id OR o.SupervisorId=@id) AND (o.OrderTags & 1) = 1 ORDER BY CASE WHEN o.SupervisorId = @id THEN 1 ELSE 0 END ASC, o.DateTimeCreated DESC"; break; }
                    case "expertall":  { sql += "WHERE (o.ExpertId=@id OR o.SupervisorId=@id) ORDER BY CASE WHEN o.SupervisorId = @id THEN 1 ELSE 0 END ASC, o.DateTimeCreated DESC"; break; }
                    case "order":      { sql += "WHERE o.orderId=@id ORDER BY o.DateTimeCreated DESC"; break; }
                    case "supervisor": { sql += "WHERE o.SupervisorId=@id AND (o.OrderTags & 1) = 1 ORDER BY o.t.DateTimeCreated DESC"; break; }
                    case "project":    { sql += "WHERE o.ProjectId=@id AND (o.OrderTags & 1) = 1 ORDER BY o.DateTimeCreated DESC"; break; }
                    case "projectall": { sql += "WHERE o.ProjectId=@id ORDER BY o.DateTimeCreated DESC"; break; }
                    case "finished":   { sql += "WHERE (o.OrderTags & 1) = 0 ORDER BY o.DateTimeCreated DESC"; break; }
                    default:           { sql += "WHERE 2=1";break;}
                    }
                List<Order> _lstOrders = new List<Order> ();
                using SqlConnection cnn = new (connString);
                await cnn.OpenAsync ();
                SqlCommand cmd = new (sql, cnn);
                cmd.Parameters.AddWithValue ("@id", id);
                SqlDataReader reader = cmd.ExecuteReader ();
                while (await reader.ReadAsync ())
                    {
                    _lstOrders.Add (new Order
                        {
                        OrderId = reader.GetInt32 (0),
                        ProjectId = reader.GetInt32 (1),
                        OrderName = reader.GetString (2),
                        OrderDetail = reader.GetString (3),
                        AdminId = reader.GetInt32 (4),
                        ExpertId = reader.GetInt32 (5),
                        SupervisorId = reader.GetInt32 (6),
                        DateTimeCreated = reader.GetString (7),
                        DateTimeFinished = reader.GetString (8),
                        SolutionDetail = reader.GetString (9),
                        OrderTags = reader.GetInt32 (10),
                        AdminName = reader.GetString (11),
                        SupervisorName = reader.GetString (12),
                        ExpertName = reader.GetString (13),
                        ProjectName = reader.GetString (14),
                        Project = new Project (),
                        OrderStata = new List<OrderStatus> (),
                        Notes = new List<Note> ()
                        });
                    }
                await cnn.CloseAsync ();
                return _lstOrders;
                }
            catch (Exception ex)
                {
                Console.WriteLine (ex.ToString());
                return new List<Order>();
                }
            }
        public async Task<bool> Update_OrderAsync (Order order)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Orders SET
                            ProjectId        =@projectid   
                            ,OrderName       =@ordername  
                            ,OrderDetail     =@orderdetail  
                            ,AdminId         =@adminid  
                            ,ExpertId        =@expertid 
                            ,SupervisorId    =@supervisorid      
                            ,DateTimeCreated =@datetimecreated 
                            ,DateTimeFinished=@datetimefinished 
                            ,SolutionDetail  =@solutiondetail
                            ,orderTags       =@orderTags 
                            WHERE orderId=@orderId ";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@projectid", order.ProjectId);
            cmd.Parameters.AddWithValue ("@ordername", order.OrderName);
            cmd.Parameters.AddWithValue ("@orderdetail", order.OrderDetail);
            cmd.Parameters.AddWithValue ("@adminid", order.AdminId);
            cmd.Parameters.AddWithValue ("@expertid", order.ExpertId);
            cmd.Parameters.AddWithValue ("@supervisorid", order.SupervisorId);
            cmd.Parameters.AddWithValue ("@datetimecreated", order.DateTimeCreated);
            cmd.Parameters.AddWithValue ("@datetimefinished", order.DateTimeFinished);
            cmd.Parameters.AddWithValue ("@solutiondetail", order.SolutionDetail);
            cmd.Parameters.AddWithValue ("@orderTags", order.OrderTags);
            cmd.Parameters.AddWithValue ("@orderId", order.OrderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Update_OrderTagsAsync (int orderId, int orderTags)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Orders SET OrderTags=@orderTags WHERE orderId=@orderId";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderTags", orderTags);
            cmd.Parameters.AddWithValue ("@orderId", orderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_OrderAsync (int orderId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"DELEE FROM Orders WHERE orderId=@orderId;
                           DELEE FROM OrderStata WHERE orderId=@orderId;
                           DELEE FROM Notes WHERE NoteType='TSK' AND NoteParentId=@orderId ";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderId", orderId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region OrderStata
        public async Task<List<Status>> Read_StataAsync ()
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "SELECT StatusId, StatusText, StatusZOrder, StatusTags FROM Stata WHERE (StatusTags & 1) = 1 ORDER BY StatusZOrder ASC";
            List<Status> _lstStata = new List<Status> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstStata.Add (new Status
                    {
                    StatusId = reader.GetInt32 (0),
                    StatusText = reader.GetString (1),
                    StatusZOrder = reader.GetInt32 (2),
                    StatusTags = reader.GetInt32 (3)
                    });
                }
            await cnn.CloseAsync ();
            return _lstStata;
            }
        public async Task<bool> Create_OrderStatusAsync (OrderStatus orderStatus)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "INSERT INTO OrderStata (OrderStatusDateTime, OrderId, StatusId) VALUES (@orderStatusdatetime, @orderid, @statusid)";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderstatusdatetime", orderStatus.OrderStatusDateTime);
            cmd.Parameters.AddWithValue ("@orderid", orderStatus.OrderId);
            cmd.Parameters.AddWithValue ("@statusid", orderStatus.StatusId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<OrderStatus>> Read_OrderStataAsync (int orderId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT os.orderStatusId, os.orderId, os.StatusId, os.orderStatusDateTime, s.StatusText 
                            FROM OrderStata os 
                            INNER JOIN Stata s on os.StatusId = s.StatusId
                            WHERE orderId=@orderId
                            ORDER BY orderStatusDateTime DESC, orderStatusId DESC";
            List<OrderStatus> _lstOrderStata = new List<OrderStatus> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderId", orderId);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstOrderStata.Add (new OrderStatus
                    {
                    OrderStatusId = reader.GetInt32 (0),
                    OrderId = reader.GetInt32 (1),
                    StatusId = reader.GetInt32 (2),
                    OrderStatusDateTime = reader.GetString (3),
                    StatusText = reader.GetString (4)
                    });
                }
            await cnn.CloseAsync ();
            return _lstOrderStata;
            }
        public async Task<bool> Delete_OrderStatusAsync (int orderStatusId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELEE FROM OrderStata WHERE orderStatusId=@orderStatusid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@orderStatusid", orderStatusId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        #region Note
        public async Task<bool> Create_NoteAsync (Note note)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"INSERT INTO Notes (
                            NoteCreatorId,
                            NoteType,
                            NoteParentId,
                            NoteDateTime,
                            NoteText,
                            NoteTags
                            )
                            VALUES (
                            @notecreatorid,
                            @notetype,
                            @noteparentid,
                            @notedatetime,
                            @notetext,
                            @notetags
                            )";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@notecreatorid", note.NoteCreatorId);
            cmd.Parameters.AddWithValue ("@notetype", note.NoteType);
            cmd.Parameters.AddWithValue ("@noteparentid", note.NoteParentId);
            cmd.Parameters.AddWithValue ("@notedatetime", note.NoteDateTime);
            cmd.Parameters.AddWithValue ("@notetext", note.NoteText);
            cmd.Parameters.AddWithValue ("@notetags", note.NoteTags);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<List<Note>> Read_NotesAsync (string type, int id)
            {
            //Tags: 1RTL, 2Important, 4ForDocumentation, 8Classified 16All
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"SELECT 
                            n.NoteId,
                            n.NoteCreatorId,
                            n.NoteType,
                            n.NoteParentId,
                            n.NoteDateTime,
                            n.NoteText,
                            n.NoteTags,
                            p.PersonName
                        FROM Notes n
                        INNER JOIN Persons p ON n.NoteCreatorId = p.PersonId
                        WHERE NoteType=@notetype AND NoteParentId=@id 
                        ORDER BY NoteDateTime DESC"; 
            List<Note> _lstNotes = new List<Note> ();
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@notetype", type);
            cmd.Parameters.AddWithValue ("@id", id);
            SqlDataReader reader = cmd.ExecuteReader ();
            while (await reader.ReadAsync ())
                {
                _lstNotes.Add (new Note
                    {
                    NoteId = reader.GetInt32 (0),
                    NoteCreatorId = reader.GetInt32 (1),                    
                    NoteType = reader.GetString (2),
                    NoteParentId = reader.GetInt32 (3),                    
                    NoteDateTime = reader.GetString (4),
                    NoteText = reader.GetString (5),
                    NoteTags = reader.GetInt32 (6),
                    NoteCreatorName = reader.GetString (7)
                    });
                }
            await cnn.CloseAsync ();
            return _lstNotes;
            }
        public async Task<bool> Update_NoteAsync (Note note)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = @"UPDATE Notes SET
                            NoteCreatorId = @notecreatorid,
                            NoteType      = @notetype,
                            NoteParentId  = @noteparentid,
                            NoteDateTime  = @notedatetime,
                            NoteText      = @notetext,
                            NoteTags      = @notetags | 16,
                            WHERE note.NoteId=@noteid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@notecreatorid", note.NoteCreatorId);
            cmd.Parameters.AddWithValue ("@notetype", note.NoteType);
            cmd.Parameters.AddWithValue ("@noteparentid", note.NoteParentId);
            cmd.Parameters.AddWithValue ("@notedatetime", note.NoteDateTime);
            cmd.Parameters.AddWithValue ("@notetext", note.NoteText);
            cmd.Parameters.AddWithValue ("@notetags", note.NoteTags);
            cmd.Parameters.AddWithValue ("@noteid", note.NoteId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        public async Task<bool> Delete_NoteAsync (int noteId)
            {
            string? connString = _config.GetConnectionString ("cnni");
            string sql = "DELETE FROM Notes WHERE NoteId=@noteid";
            using SqlConnection cnn = new (connString);
            await cnn.OpenAsync ();
            SqlCommand cmd = new (sql, cnn);
            cmd.Parameters.AddWithValue ("@noteid", noteId);
            int i = await cmd.ExecuteNonQueryAsync ();
            await cnn.CloseAsync ();
            return true;
            }
        #endregion
        }
    }
