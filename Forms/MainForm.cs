using System;
using System.Windows.Forms;

namespace CinemaAutomation.Forms
{
    public partial class MainForm : Form
    {
        private int _userId;
        private string _role;

        public MainForm(int userId, string role)
        {
            InitializeComponent();
            _userId = userId;
            _role = role;
            lblWelcome.Text = $"Welcome, {_role} (ID: {_userId})";

            // Full Screen
            this.WindowState = FormWindowState.Maximized;
            
            // Center Buttons (Simple approach: Anchor or Dock, but let's just center them on Load or Resize)
            // For now, let's just make the form start maximized.
            
            ConfigurePermissions();
        }

        private void ConfigurePermissions()
        {
            if (_role == "Staff")
            {
                // Allow Manage Sessions
                btnSessions.Visible = true;
                btnManageUsers.Visible = false;
                
                // Manage Movies - Allow Editing for Staff now
                btnMovies.Text = "🎬\nMANAGE MOVIES";
                btnMovies.Enabled = true; 
            }
            else if (_role == "Customer")
            {
                // Customer: Buy ONLY
                btnMovies.Visible = false;
                btnSessions.Visible = false;
                btnManageUsers.Visible = false;

                btnTickets.Text = "🎟️\nBUY TICKETS";
                btnTickets.Enabled = true;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ApplyTheme();
            CenterControls();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterControls();
        }

        private void ApplyTheme()
        {
            // Fun & Vibrant Background
            try {
                this.BackgroundImage = System.Drawing.Image.FromFile("cinema_fun_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            } catch {
                this.BackColor = System.Drawing.Color.FromArgb(40, 20, 60); 
            }
            
            // Header Style - brighter
            lblWelcome.ForeColor = System.Drawing.Color.White;
            lblWelcome.BackColor = System.Drawing.Color.Transparent;
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblWelcome.AutoSize = false;
            lblWelcome.Height = 120; // More space
            lblWelcome.Dock = DockStyle.Top;
            // Drop shadow effect logic could be here, but let's keep it simple

            // Button Styles - Vibrant Colors (Flat UI colors)
            StyleButton(btnMovies, "🎬\nMOVIES", System.Drawing.Color.FromArgb(255, 59, 48)); // Vibrant Red
            StyleButton(btnSessions, "📅\nSESSIONS", System.Drawing.Color.FromArgb(255, 149, 0)); // Vibrant Orange
            StyleButton(btnTickets, "🎟️\nTICKETS", System.Drawing.Color.FromArgb(76, 217, 100)); // Vibrant Green
            StyleButton(btnManageUsers, "👥\nUSERS", System.Drawing.Color.FromArgb(0, 122, 255)); // Vibrant Blue
            StyleButton(btnProfile, "👤\nPROFILE", System.Drawing.Color.FromArgb(88, 86, 214)); // Vibrant Purple
            StyleButton(btnLogout, "🚪\nLOGOUT", System.Drawing.Color.FromArgb(142, 142, 147)); // Gray
        }

        private void StyleButton(Button btn, string text, System.Drawing.Color color)
        {
            btn.Text = text;
            btn.BackColor = color; // Solid vibrant color
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0; // Clean flat look
            // btn.FlatAppearance.BorderColor = System.Drawing.Color.White; 
            btn.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold); // Bold Fun Font
            btn.Size = new System.Drawing.Size(260, 160); 
            btn.Cursor = Cursors.Hand;
        }

        private void CenterControls()
        {
            // Calculate total width of visible buttons
            int totalWidth = 0;
            int spacing = 20;
            int visibleCount = 0;

            if (btnMovies.Visible) { totalWidth += btnMovies.Width; visibleCount++; }
            if (btnSessions.Visible) { totalWidth += btnSessions.Width; visibleCount++; }
            if (btnTickets.Visible) { totalWidth += btnTickets.Width; visibleCount++; }
            if (btnManageUsers.Visible) { totalWidth += btnManageUsers.Width; visibleCount++; }
            if (btnProfile.Visible) { totalWidth += btnProfile.Width; visibleCount++; }
            if (btnLogout.Visible) { totalWidth += btnLogout.Width; visibleCount++; }

            if (visibleCount > 1)
                totalWidth += (visibleCount - 1) * spacing;

            int startX = (this.ClientSize.Width - totalWidth) / 2;
            int centerY = (this.ClientSize.Height - btnMovies.Height) / 2; // Assuming all buttons have same height

            int currentX = startX;

            if (btnMovies.Visible)
            {
                btnMovies.Location = new System.Drawing.Point(currentX, centerY);
                currentX += btnMovies.Width + spacing;
            }

            if (btnSessions.Visible)
            {
                btnSessions.Location = new System.Drawing.Point(currentX, centerY);
                currentX += btnSessions.Width + spacing;
            }

            if (btnTickets.Visible)
            {
                btnTickets.Location = new System.Drawing.Point(currentX, centerY);
                currentX += btnTickets.Width + spacing;
            }
            
            if (btnManageUsers.Visible)
            {
                 btnManageUsers.Location = new System.Drawing.Point(currentX, centerY);
                 currentX += btnManageUsers.Width + spacing;
            }

            if (btnProfile.Visible)
            {
                 btnProfile.Location = new System.Drawing.Point(currentX, centerY);
                 currentX += btnProfile.Width + spacing;
            }
            
            if (btnLogout.Visible)
            {
                btnLogout.Location = new System.Drawing.Point(currentX, centerY);
            }
        }

        private void btnMovies_Click(object sender, EventArgs e)
        {
            // Allow both Admin and Staff to edit
            bool isReadOnly = false; 
            MovieForm movieForm = new MovieForm(isReadOnly);
            movieForm.ShowDialog();
        }

        private void btnSessions_Click(object sender, EventArgs e)
        {
            SessionForm sessionForm = new SessionForm();
            sessionForm.ShowDialog();
        }

        private void btnTickets_Click(object sender, EventArgs e)
        {
            TicketForm ticketForm = new TicketForm(_userId, _role);
            ticketForm.ShowDialog();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            ManageUsersForm usersForm = new ManageUsersForm();
            usersForm.ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            ProfileForm profileForm = new ProfileForm(_userId);
            profileForm.ShowDialog();
        }

        public bool IsLogout { get; private set; } = false;

        private void btnLogout_Click(object sender, EventArgs e)
        {
            IsLogout = true;
            this.Close();
        }



        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!IsLogout)
            {
                Application.Exit();
            }
        }
    }
}
