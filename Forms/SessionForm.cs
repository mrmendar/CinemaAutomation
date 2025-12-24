using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class SessionForm : Form
    {
        public SessionForm()
        {
            InitializeComponent();
        }

        private void SessionForm_Load(object sender, EventArgs e)
        {
            LoadSessions();
            LoadMovies();
            LoadHalls();
            dgvSessions.SelectionChanged += DgvSessions_SelectionChanged;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
             try {
                this.BackgroundImage = Image.FromFile("cinema_fun_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            } catch {
                this.BackColor = Color.FromArgb(40, 20, 60);
            }
             foreach(Control c in this.Controls) {
                if(c is Label) {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.Cyan;
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }

        private void DgvSessions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSessions.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSessions.SelectedRows[0];
                
                // CRITICAL FIX: Skip if this is the "new row" placeholder
                if (row.IsNewRow) return;

                // Try to set values, checking for DBNull to avoid crashes
                try {
                    string title = row.Cells["title"].Value != DBNull.Value ? row.Cells["title"].Value.ToString() : "";
                    string hall = row.Cells["hallname"].Value != DBNull.Value ? row.Cells["hallname"].Value.ToString() : "";
                    
                    if (!string.IsNullOrEmpty(title))
                        cmbMovies.SelectedIndex = cmbMovies.FindStringExact(title);
                    
                    if (!string.IsNullOrEmpty(hall))
                        cmbHalls.SelectedIndex = cmbHalls.FindStringExact(hall);
                    
                    if (row.Cells["sessiontime"].Value != DBNull.Value)
                        dtpSessionTime.Value = Convert.ToDateTime(row.Cells["sessiontime"].Value);
                    
                    if (row.Cells["price"].Value != DBNull.Value)
                        txtPrice.Text = row.Cells["price"].Value.ToString();

                } catch { 
                    // Silent fail for selection issues, preventing UI crash
                }
            }
        }

        private void LoadSessions()
        {
            try
            {
                string query = @"
                    SELECT s.SessionID, m.Title, h.HallName, s.SessionTime, s.Price 
                    FROM Sessions s
                    JOIN Movies m ON s.MovieID = m.MovieID
                    JOIN Halls h ON s.HallID = h.HallID
                    ORDER BY s.SessionTime DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvSessions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sessions: " + ex.Message);
            }
        }

        private void LoadMovies()
        {
            try
            {
                string query = "SELECT MovieID, Title FROM Movies";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                cmbMovies.DisplayMember = "Title";
                cmbMovies.ValueMember = "movieid"; // Postgres returns lowercase
                cmbMovies.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading movies: " + ex.Message);
            }
        }

        private void LoadHalls()
        {
            try
            {
                string query = "SELECT HallID, HallName FROM Halls";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                cmbHalls.DisplayMember = "HallName";
                cmbHalls.ValueMember = "hallid"; // Postgres returns lowercase
                cmbHalls.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading halls: " + ex.Message);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMovies.SelectedValue == null || cmbHalls.SelectedValue == null)
                {
                    MessageBox.Show("Please select a movie and a hall.");
                    return;
                }

                int movieId = Convert.ToInt32(cmbMovies.SelectedValue);
                int hallId = Convert.ToInt32(cmbHalls.SelectedValue);
                DateTime sessionTime = dtpSessionTime.Value;
                decimal price = decimal.Parse(txtPrice.Text);

                // Using Stored Procedure sp_CreateSession
                string query = "CALL sp_CreateSession(@movieId, @hallId, @sessionTime, @price)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@movieId", movieId),
                    new NpgsqlParameter("@hallId", hallId),
                    new NpgsqlParameter("@sessionTime", sessionTime),
                    new NpgsqlParameter("@price", price)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Session created successfully!");
                LoadSessions();
            }
            catch (FormatException)
            {
                MessageBox.Show("Price must be a valid number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating session: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
             if (dgvSessions.SelectedRows.Count == 0) return;

             try
            {
                int sessionId = Convert.ToInt32(dgvSessions.SelectedRows[0].Cells["sessionid"].Value);
                int hallId = Convert.ToInt32(cmbHalls.SelectedValue);
                DateTime sessionTime = dtpSessionTime.Value;
                decimal price = decimal.Parse(txtPrice.Text);

                // Note: We are NOT updating MovieID as per my decision (schema sp_UpdateSession doesn't take it)
                // If user really wants to switch movie, they should delete (not impl) and recreate, or we update SP.
                // User said: "tarihini değiştirmek, hall değiştirmek, fiyat değiştirmek". Didn't explicitly say Movie.

                string query = "CALL sp_UpdateSession(@id, @time, @hall, @price)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@id", sessionId),
                    new NpgsqlParameter("@time", sessionTime),
                    new NpgsqlParameter("@hall", hallId),
                    new NpgsqlParameter("@price", price)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Session updated successfully!");
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating session: " + ex.Message);
            }
        }
    }
}
