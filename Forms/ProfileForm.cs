using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class ProfileForm : Form
    {
        private int _userId;
        private string _role; // Need to preserve role during update

        public ProfileForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
            ApplyTheme();
        }

        private void LoadUserProfile()
        {
            try
            {
                string query = "SELECT Username, Password, Role, FullName FROM Users WHERE UserID = @id";
                NpgsqlParameter[] p = { new NpgsqlParameter("@id", _userId) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtUsername.Text = row["username"].ToString();
                    txtPassword.Text = row["password"].ToString();
                    txtFullName.Text = row["fullname"].ToString();
                    _role = row["role"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Full Name and Password cannot be empty.");
                    return;
                }

                // Call sp_UpdateUser
                // sp_UpdateUser(p_UserID, p_Username, p_Password, p_Role, p_FullName)
                string query = "CALL sp_UpdateUser(@id, @username, @password, @role, @fullname)";
                NpgsqlParameter[] p = {
                    new NpgsqlParameter("@id", _userId),
                    new NpgsqlParameter("@username", txtUsername.Text),
                    new NpgsqlParameter("@password", txtPassword.Text),
                    new NpgsqlParameter("@role", _role),
                    new NpgsqlParameter("@fullname", txtFullName.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, p);
                MessageBox.Show("Profile updated successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
