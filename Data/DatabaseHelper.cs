using System;
using Npgsql;
using System.Data;

namespace CinemaAutomation.Data
{
    public static class DatabaseHelper
    {
        
        private static string ConnectionString = "Host=localhost;Port=3434;Username=postgres;Password=admin123;Database=CinemaDB";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        public static DataTable ExecuteQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static void ExecuteNonQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void EnsureDatabaseMigration()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                
                
                try {
                    using (var cmd = new NpgsqlCommand("ALTER TABLE Movies ADD COLUMN ImagePath VARCHAR(255);", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                } catch (PostgresException) { }

                string spAdd = @"CREATE OR REPLACE PROCEDURE sp_AddMovie(p_Title VARCHAR, p_Genre VARCHAR, p_Duration INT, p_Description TEXT, p_ImagePath VARCHAR) LANGUAGE plpgsql AS $$ BEGIN INSERT INTO Movies (Title, Genre, DurationMinutes, Description, ImagePath) VALUES (p_Title, p_Genre, p_Duration, p_Description, p_ImagePath); END; $$;";
                using(var cmd = new NpgsqlCommand(spAdd, conn)) { cmd.ExecuteNonQuery(); }

                string spUpdate = @"CREATE OR REPLACE PROCEDURE sp_UpdateMovie(p_MovieID INT, p_Title VARCHAR, p_Genre VARCHAR, p_Duration INT, p_Description TEXT, p_ImagePath VARCHAR) LANGUAGE plpgsql AS $$ BEGIN UPDATE Movies SET Title = p_Title, Genre = p_Genre, DurationMinutes = p_Duration, Description = p_Description, ImagePath = p_ImagePath WHERE MovieID = p_MovieID; END; $$;";
                using(var cmd = new NpgsqlCommand(spUpdate, conn)) { cmd.ExecuteNonQuery(); }

                
                
                
                try {
                     
                     using (var cmd = new NpgsqlCommand("ALTER TABLE Users DROP CONSTRAINT IF EXISTS users_role_check", conn)) { cmd.ExecuteNonQuery(); }
                } catch { }
                 try {
                     using (var cmd = new NpgsqlCommand("ALTER TABLE Users ADD CONSTRAINT users_role_check CHECK (Role IN ('Admin', 'Staff', 'Customer'))", conn)) { cmd.ExecuteNonQuery(); }
                } catch { }

                
                var checkHall = new NpgsqlCommand("SELECT COUNT(*) FROM Halls WHERE HallName = 'Hall C'", conn);
                if (Convert.ToInt32(checkHall.ExecuteScalar()) == 0)
                {
                    string insertHalls = "INSERT INTO Halls (HallName, Capacity) VALUES ('Hall C', 40), ('Hall D', 40), ('Hall E', 60), ('Hall F', 60), ('Hall G', 80), ('Hall H', 80), ('Hall I', 100), ('Hall J', 120);";
                    using (var cmd = new NpgsqlCommand(insertHalls, conn)) { cmd.ExecuteNonQuery(); }
                }

                
                string spReg = @"CREATE OR REPLACE PROCEDURE sp_RegisterUser(p_Username VARCHAR, p_Password VARCHAR, p_FullName VARCHAR) LANGUAGE plpgsql AS $$ BEGIN INSERT INTO Users (Username, Password, Role, FullName) VALUES (p_Username, p_Password, 'Customer', p_FullName); END; $$;";
                using(var cmd = new NpgsqlCommand(spReg, conn)) { cmd.ExecuteNonQuery(); }

               
                string spUpUser = @"CREATE OR REPLACE PROCEDURE sp_UpdateUser(p_UserID INT, p_Username VARCHAR, p_Password VARCHAR, p_Role VARCHAR, p_FullName VARCHAR) LANGUAGE plpgsql AS $$ BEGIN UPDATE Users SET Username = p_Username, Password = p_Password, Role = p_Role, FullName = p_FullName WHERE UserID = p_UserID; END; $$;";
                using(var cmd = new NpgsqlCommand(spUpUser, conn)) { cmd.ExecuteNonQuery(); }

                
                string spDelUser = @"CREATE OR REPLACE PROCEDURE sp_DeleteUser(p_UserID INT) LANGUAGE plpgsql AS $$ BEGIN DELETE FROM Users WHERE UserID = p_UserID; END; $$;";
                using(var cmd = new NpgsqlCommand(spDelUser, conn)) { cmd.ExecuteNonQuery(); }

                
                string spCancel = @"CREATE OR REPLACE PROCEDURE sp_CancelTicket(p_TicketID INT) LANGUAGE plpgsql AS $$ BEGIN DELETE FROM Tickets WHERE TicketID = p_TicketID; END; $$;";
                using(var cmd = new NpgsqlCommand(spCancel, conn)) { cmd.ExecuteNonQuery(); }

                 
                string spUpSess = @"CREATE OR REPLACE PROCEDURE sp_UpdateSession(p_SessionID INT, p_SessionTime TIMESTAMP, p_HallID INT, p_Price DECIMAL) LANGUAGE plpgsql AS $$ BEGIN UPDATE Sessions SET SessionTime = p_SessionTime, HallID = p_HallID, Price = p_Price WHERE SessionID = p_SessionID; END; $$;";
                using(var cmd = new NpgsqlCommand(spUpSess, conn)) { cmd.ExecuteNonQuery(); }
            }
        }
    }
}
