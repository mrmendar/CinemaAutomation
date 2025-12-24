using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using CinemaAutomation.Data;

namespace CinemaAutomation.Forms
{
    public partial class MovieForm : Form
    {
        private bool _isReadOnly;
        private DataTable _movieTable;

        public MovieForm(bool isReadOnly = false)
        {
            InitializeComponent();
            _isReadOnly = isReadOnly;
            dgvMovies.SelectionChanged += dgvMovies_SelectionChanged;
        }

        private void MovieForm_Load(object sender, EventArgs e)
        {
            if (_isReadOnly)
            {
                // Hide editing controls
                txtTitle.Visible = false;
                txtGenre.Visible = false;
                txtDuration.Visible = false;
                txtDescription.Visible = false;
                txtImagePath.Visible = false;
                
                btnAdd.Visible = false;
                btnDelete.Visible = false;
                btnBrowse.Visible = false;

                lblTitle.Visible = false;
                lblGenre.Visible = false;
                lblDuration.Visible = false;
                lblDescription.Visible = false;
                lblImage.Visible = false;
                
                // Hide new controls
                btnUpdate.Visible = false;
                lblSearch.Visible = true; // Search allowed for everyone? Maybe. Let's keep it visible.
                txtSearch.Visible = true;

                this.Text = "Movie List";
                
                // Resize DataGridView to fill the space
                dgvMovies.Height = this.ClientSize.Height - 24;
            }

            LoadMovies();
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

        private void LoadMovies()
        {
            try
            {
                string query = "SELECT * FROM Movies";
                _movieTable = DatabaseHelper.ExecuteQuery(query);
                dgvMovies.DataSource = _movieTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading movies: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtTitle.Text;
                string genre = txtGenre.Text;
                int duration = int.Parse(txtDuration.Text);
                string description = txtDescription.Text;
                string imagePath = txtImagePath.Text;

                // Using Stored Procedure sp_AddMovie
                string query = "CALL sp_AddMovie(@title, @genre, @duration, @description, @imagePath)";
                NpgsqlParameter[] parameters = {
                    new NpgsqlParameter("@title", title),
                    new NpgsqlParameter("@genre", genre),
                    new NpgsqlParameter("@duration", duration),
                    new NpgsqlParameter("@description", description),
                    new NpgsqlParameter("@imagePath", imagePath)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Movie added successfully!");
                LoadMovies();
                ClearFields();
            }
            catch (FormatException)
            {
                MessageBox.Show("Duration must be a number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding movie: " + ex.Message);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = ofd.FileName;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count > 0)
            {
                try
                {
                    int movieId = Convert.ToInt32(dgvMovies.SelectedRows[0].Cells["movieid"].Value);
                    string query = "DELETE FROM Movies WHERE MovieID = @id";
                    NpgsqlParameter[] parameters = { new NpgsqlParameter("@id", movieId) };
                    
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Movie deleted.");
                    LoadMovies();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting movie: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtGenre.Clear();
            txtDuration.Clear();
            txtDescription.Clear();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
             if (dgvMovies.SelectedRows.Count > 0)
            {
                try
                {
                    int movieId = Convert.ToInt32(dgvMovies.SelectedRows[0].Cells["movieid"].Value);
                    string title = txtTitle.Text;
                    string genre = txtGenre.Text;
                    int duration = int.Parse(txtDuration.Text);
                    string description = txtDescription.Text;
                    string imagePath = txtImagePath.Text; 

                    string query = "CALL sp_UpdateMovie(@id, @title, @genre, @duration, @description, @imagePath)";
                    NpgsqlParameter[] parameters = {
                        new NpgsqlParameter("@id", movieId),
                        new NpgsqlParameter("@title", title),
                        new NpgsqlParameter("@genre", genre),
                        new NpgsqlParameter("@duration", duration),
                        new NpgsqlParameter("@description", description),
                        new NpgsqlParameter("@imagePath", imagePath)
                    };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Movie updated successfully!");
                    LoadMovies();
                    ClearFields();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Duration must be a number.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating movie: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a movie to update.");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_movieTable != null)
            {
                string filter = txtSearch.Text.Replace("'", "''");
                _movieTable.DefaultView.RowFilter = string.Format("Title LIKE '%{0}%' OR Genre LIKE '%{0}%'", filter);
            }
        }

        private void dgvMovies_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count > 0 && !_isReadOnly)
            {
                try {
                    var row = dgvMovies.SelectedRows[0];
                    // cell names might be case sensitive depending on DB driver but usually come as column names from query
                    // Postgres returns lowercase by default if not quoted in creation. Schema has them mixed case but Postgres folds to lower unless quoted.
                    // Let's check Schema... "Title", "Genre" etc are created without quotes so they are lowercase in Postgres result sets usually? 
                    // Wait, in previous LoadMovies it was just SELECT *. 
                    // Let's try flexible access or check standard behavior. Npgsql usually returns lowercase column names?
                    // Actually, let's look at `btnDelete` in original file: `dgvMovies.SelectedRows[0].Cells["movieid"].Value` -> "movieid" is lowercase there.
                    // So I should use lowercase for others too probably.
                    
                    if (row.Cells["title"].Value != DBNull.Value) txtTitle.Text = row.Cells["title"].Value.ToString();
                    if (row.Cells["genre"].Value != DBNull.Value) txtGenre.Text = row.Cells["genre"].Value.ToString();
                    if (row.Cells["durationminutes"].Value != DBNull.Value) txtDuration.Text = row.Cells["durationminutes"].Value.ToString();
                    if (row.Cells["description"].Value != DBNull.Value) txtDescription.Text = row.Cells["description"].Value.ToString();
                    if (row.Cells["imagepath"].Value != DBNull.Value) txtImagePath.Text = row.Cells["imagepath"].Value.ToString();
                } catch { } // Ignore errors during selection change to avoid annoying popups
            }
        }
    }
}
