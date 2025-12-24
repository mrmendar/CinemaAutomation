using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ApplyModernTheme();
            CenterCard();
        }

        private void ApplyModernTheme()
        {
            try
            {
                this.BackgroundImage = System.Drawing.Image.FromFile("cinema_fun_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                this.BackColor = System.Drawing.Color.FromArgb(240, 240, 255);
            }

        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterCard();
        }

        private void CenterCard()
        {
            if (pnlLoginCard != null)
            {
                pnlLoginCard.Location = new System.Drawing.Point(
                    (this.ClientSize.Width - pnlLoginCard.Width) / 2,
                    (this.ClientSize.Height - pnlLoginCard.Height) / 2
                );
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            try
            {
                // Using the Stored Procedure sp_UserLogin
                string query = "SELECT * FROM sp_UserLogin(@username, @password)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@username", username),
                    new NpgsqlParameter("@password", password)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

                if (result.Rows.Count > 0)
                {
                    int userId = Convert.ToInt32(result.Rows[0]["userid"]);
                    string role = result.Rows[0]["role"].ToString();

                    MessageBox.Show($"Welcome, {role}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open Main Dashboard
                    MainForm mainForm = new MainForm(userId, role);
                    mainForm.FormClosed += (s, args) =>
                    {
                        if (mainForm.IsLogout)
                        {
                            this.Show();
                            txtPassword.Clear();
                            // txtUsername.Clear(); // Keep username for convenience? Let's clear both.
                            txtUsername.Clear();
                        }
                    };
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }

        private void pnlLoginCard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
