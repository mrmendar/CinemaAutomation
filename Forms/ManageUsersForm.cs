using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class ManageUsersForm : Form
    {
        public ManageUsersForm()
        {
            InitializeComponent();
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            LoadUsers();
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
                 if(c is CheckBox) {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.Cyan;
                }
            }
             lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
             
             // GroupBox
             grpEdit.BackColor = Color.FromArgb(150, 0, 0, 0); // Semi-Transparent
             grpEdit.ForeColor = Color.White;
        }

        private void LoadUsers()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT UserID, Username, Role, FullName, Password FROM Users ORDER BY UserID");
                dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsers.SelectedRows[0];
                txtUsername.Text = row.Cells["username"].Value.ToString();
                // Password usually shouldn't be shown, but for simplicity we load it (it's plain text in this demo)
                txtPassword.Text = row.Cells["password"].Value.ToString(); 
                txtFullName.Text = row.Cells["fullname"].Value.ToString(); // fullname might be lowercase in Postgres
                
                string role = row.Cells["role"].Value.ToString();
                if (cmbRole.Items.Contains(role)) cmbRole.SelectedItem = role;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
             if (dgvUsers.SelectedRows.Count == 0) return;
             
             try {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["userid"].Value);
                string username = txtUsername.Text;
                string password = txtPassword.Text; // Assuming we update password too
                string role = cmbRole.SelectedItem.ToString();
                string fullName = txtFullName.Text;

                string query = "CALL sp_UpdateUser(@id, @username, @password, @role, @fullname)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@id", userId),
                    new NpgsqlParameter("@username", username),
                    new NpgsqlParameter("@password", password),
                    new NpgsqlParameter("@role", role),
                    new NpgsqlParameter("@fullname", fullName)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("User updated successfully!");
                LoadUsers();
             } catch (Exception ex) {
                 MessageBox.Show("Error updating user: " + ex.Message);
             }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0 || MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.No) return;

             try {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["userid"].Value);
                string query = "CALL sp_DeleteUser(@id)";
                NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", userId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                 MessageBox.Show("User deleted.");
                 LoadUsers();
             } catch (Exception ex) {
                 MessageBox.Show("Error deleting user: " + ex.Message);
             }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }
    }
}
