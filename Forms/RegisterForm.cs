using System;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            try {
                this.BackgroundImage = Image.FromFile("cinema_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            } catch {
                this.BackColor = Color.FromArgb(20, 20, 35);
            }

            foreach(Control c in this.Controls) {
                if(c is Label) {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.Cyan;
                    c.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); // Override title font size

            btnRegister.BackColor = Color.FromArgb(200, 46, 204, 113); // Green
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.Cursor = Cursors.Hand;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                // Call sp_RegisterUser
                string query = "CALL sp_RegisterUser(@username, @password, @fullname)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@username", txtUsername.Text),
                    new NpgsqlParameter("@password", txtPassword.Text),
                    new NpgsqlParameter("@fullname", txtFullName.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Registration successful! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (PostgresException pex)
            {
                if (pex.SqlState == "23505") // Unique violation (username)
                {
                     MessageBox.Show("Username already exists. Please choose another one.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database Error: " + pex.MessageText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
