using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;
using System.Collections.Generic;

namespace CinemaAutomation.Forms
{
    public partial class TicketForm : Form
    {
        private int _currentUserId;
        private string _userRole;
        private string _currentUserFullName;
        private string _selectedSeat = null;
        private CheckBox _chkRefundMode;

        public TicketForm(int userId, string role)
        {
            InitializeComponent();
            _currentUserId = userId;
            _userRole = role;
        }

        private void TicketForm_Load(object sender, EventArgs e)
        {
            FetchUserDetails();
            ApplyTheme();
            LoadSessions();
            SetupRoleUI();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            if (string.Equals(_userRole, "Customer", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                string query = "SELECT FullName FROM Users WHERE Role = 'Customer' ORDER BY FullName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "fullname";
                cmbCustomer.ValueMember = "fullname"; 
            }
            catch { }
        }

        private void FetchUserDetails()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT FullName FROM Users WHERE UserID = {_currentUserId}");
                if (dt.Rows.Count > 0) _currentUserFullName = dt.Rows[0]["fullname"].ToString();
            }
            catch { _currentUserFullName = "Unknown"; }
        }

        private void SetupRoleUI()
        {
            
            if (string.Equals(_userRole, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                
                cmbCustomer.Visible = false;
                
                foreach (Control c in this.Controls) { if (c is Label l && l.Text.Contains("Customer")) c.Visible = false; }

                btnBuy.Text = "Buy Ticket";
            }
            else
            {
              
                btnBuy.Text = "Sell Ticket";

               
                _chkRefundMode = new CheckBox();
                _chkRefundMode.Text = "⚠️ Refund Mode (Cancel Ticket)";
                _chkRefundMode.ForeColor = Color.White; 
                _chkRefundMode.BackColor = Color.FromArgb(50, 0, 0, 0); 
                _chkRefundMode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                _chkRefundMode.AutoSize = true;
                _chkRefundMode.Cursor = Cursors.Hand;
                _chkRefundMode.Location = new Point(btnBuy.Location.X, btnBuy.Location.Y + btnBuy.Height + 10);
                _chkRefundMode.CheckedChanged += (s, ev) =>
                {
                    if (cmbSessions.SelectedValue != null && int.TryParse(cmbSessions.SelectedValue.ToString(), out int sid)) LoadSeats(sid);
                };
                this.Controls.Add(_chkRefundMode);
                _chkRefundMode.BringToFront();
            }
        }

        private void ApplyTheme()
        {
            try
            {
                this.BackgroundImage = Image.FromFile("cinema_fun_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                this.BackColor = Color.FromArgb(40, 20, 60);
            }

            
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.Cyan;
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }

           
            pnlSeats.BackColor = Color.FromArgb(100, 0, 0, 0); 

          
            btnBuy.BackColor = Color.FromArgb(200, 46, 204, 113);
            btnBuy.ForeColor = Color.White;
            btnBuy.FlatStyle = FlatStyle.Flat;
            btnBuy.FlatAppearance.BorderSize = 0;
            btnBuy.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBuy.Cursor = Cursors.Hand;
        }

        private void LoadSessions()
        {
            try
            {
                string query = @"
                    SELECT s.SessionID, m.Title || ' - ' || h.HallName || ' (' || s.SessionTime || ')' as DisplayName 
                    FROM Sessions s
                    JOIN Movies m ON s.MovieID = m.MovieID
                    JOIN Halls h ON s.HallID = h.HallID
                    ORDER BY s.SessionTime DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                cmbSessions.DisplayMember = "DisplayName";
                cmbSessions.ValueMember = "sessionid"; 
                cmbSessions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sessions: " + ex.Message);
            }
        }

        private int _loadedSessionId = -1;

        private void cmbSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSessions.SelectedValue != null)
            {
                if (int.TryParse(cmbSessions.SelectedValue.ToString(), out int sessionId))
                {
                    if (sessionId != _loadedSessionId)
                    {
                        LoadSeats(sessionId);
                    }
                }
            }
        }

        private void LoadSeats(int sessionId)
        {
            _loadedSessionId = sessionId;
            pnlSeats.Controls.Clear();
            _selectedSeat = null;
            lblSelectedSeatValue.Text = "None";

            try
            {
                
                string capacityQuery = @"
                    SELECT h.Capacity, m.ImagePath 
                    FROM Sessions s 
                    JOIN Halls h ON s.HallID = h.HallID 
                    JOIN Movies m ON s.MovieID = m.MovieID
                    WHERE s.SessionID = @sessionId";

                NpgsqlParameter[] capParams = { new NpgsqlParameter("@sessionId", sessionId) };
                DataTable dtCap = DatabaseHelper.ExecuteQuery(capacityQuery, capParams);

                if (dtCap.Rows.Count == 0) return;
                int capacity = Convert.ToInt32(dtCap.Rows[0]["capacity"]);
                string imagePath = dtCap.Rows[0]["imagepath"] != DBNull.Value ? dtCap.Rows[0]["imagepath"].ToString() : null;

                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    pbMoviePoster.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pbMoviePoster.Image = null;
                }

                string soldQuery = "SELECT SeatNumber FROM Tickets WHERE SessionID = @sessionId";
                
                NpgsqlParameter[] soldParams = { new NpgsqlParameter("@sessionId", sessionId) };
                DataTable dtSold = DatabaseHelper.ExecuteQuery(soldQuery, soldParams);
                HashSet<string> soldSeats = new HashSet<string>();
                foreach (DataRow row in dtSold.Rows)
                {
                    soldSeats.Add(row["seatnumber"].ToString());
                }

                // Generate Buttons
                for (int i = 1; i <= capacity; i++)
                {
                    string seatNum = i.ToString();
                    Button btn = new Button();
                    btn.Text = seatNum;
                    btn.Width = 50;
                    btn.Height = 50;
                    btn.Margin = new Padding(5);

                    if (soldSeats.Contains(seatNum))
                    {
                        btn.BackColor = Color.FromArgb(150, 255, 0, 0); 
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;

                        
                        if (_chkRefundMode != null && _chkRefundMode.Checked)
                        {
                            btn.Enabled = true;
                            btn.Cursor = Cursors.Hand;
                            btn.Click += Seat_Click; 
                        }
                        else
                        {
                            btn.Enabled = false;
                        }
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(150, 0, 255, 0); 
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderColor = Color.Lime;
                        btn.FlatAppearance.BorderSize = 1;
                        btn.ForeColor = Color.White;
                        btn.Click += Seat_Click;
                    }

                    pnlSeats.Controls.Add(btn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading seats: " + ex.Message);
            }
        }

        private void Seat_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            if (_chkRefundMode != null && _chkRefundMode.Checked)
            {
                if (btn.BackColor == Color.FromArgb(150, 255, 0, 0)) 
                {
                    if (MessageBox.Show($"Refund ticket for Seat {btn.Text}?", "Confirm Refund", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        try
                        {
                           
                            int sid = Convert.ToInt32(cmbSessions.SelectedValue);

                            
                            string getTicketId = $"SELECT TicketID FROM Tickets WHERE SessionID={sid} AND SeatNumber='{btn.Text}'";
                            DataTable dtT = DatabaseHelper.ExecuteQuery(getTicketId);
                            if (dtT.Rows.Count > 0)
                            {
                                int tid = Convert.ToInt32(dtT.Rows[0][0]);
                                DatabaseHelper.ExecuteNonQuery($"CALL sp_CancelTicket({tid})");
                                MessageBox.Show("Refund Successful.");
                                LoadSeats(sid);
                            }
                        }
                        catch (Exception ex) { MessageBox.Show("Refund Failed: " + ex.Message); }
                    }
                    return; 
                }
                return; 
            }

            _selectedSeat = btn.Text;
            lblSelectedSeatValue.Text = _selectedSeat;

            
            foreach (Control c in pnlSeats.Controls)
            {
                if (c is Button b && b.Enabled) 
                {
                    if (b.BackColor != Color.FromArgb(150, 255, 0, 0)) 
                        b.BackColor = Color.FromArgb(150, 0, 255, 0);
                }
            }
            btn.BackColor = Color.Yellow; 
            btn.FlatAppearance.BorderColor = Color.White;
            btn.FlatAppearance.BorderSize = 2;
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (_selectedSeat == null)
            {
                MessageBox.Show("Please select a seat.");
                return;
            }

            if (!string.Equals(_userRole, "Customer", StringComparison.OrdinalIgnoreCase) && cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            try
            {
                int sessionId = Convert.ToInt32(cmbSessions.SelectedValue);
                string customerName = string.Equals(_userRole, "Customer", StringComparison.OrdinalIgnoreCase) ? _currentUserFullName : cmbCustomer.Text;

                
                string query = "CALL sp_SellTicket(@sessionId, @seatNumber, @soldBy, @customerName)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@sessionId", sessionId),
                    new NpgsqlParameter("@seatNumber", _selectedSeat),
                    new NpgsqlParameter("@soldBy", _currentUserId),
                    new NpgsqlParameter("@customerName", customerName)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Ticket sold successfully!");
                LoadSeats(sessionId); 
               
            }
            catch (PostgresException pex)
            {
                
                MessageBox.Show("Database Error: " + pex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selling ticket: " + ex.Message);
            }
        }

        private void pnlSeats_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
