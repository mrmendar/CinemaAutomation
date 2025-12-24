namespace CinemaAutomation.Forms
{
    partial class SessionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.cmbMovies = new System.Windows.Forms.ComboBox();
            this.cmbHalls = new System.Windows.Forms.ComboBox();
            this.dtpSessionTime = new System.Windows.Forms.DateTimePicker();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblMovie = new System.Windows.Forms.Label();
            this.lblHall = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.SuspendLayout();
            
            this.dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSessions.Location = new System.Drawing.Point(12, 12);
            this.dgvSessions.Name = "dgvSessions";
            this.dgvSessions.RowTemplate.Height = 25;
            this.dgvSessions.Size = new System.Drawing.Size(760, 250);
            this.dgvSessions.TabIndex = 0;
            
            this.cmbMovies.FormattingEnabled = true;
            this.cmbMovies.Location = new System.Drawing.Point(100, 280);
            this.cmbMovies.Name = "cmbMovies";
            this.cmbMovies.Size = new System.Drawing.Size(200, 23);
            this.cmbMovies.TabIndex = 1;
           
            this.cmbHalls.FormattingEnabled = true;
            this.cmbHalls.Location = new System.Drawing.Point(100, 320);
            this.cmbHalls.Name = "cmbHalls";
            this.cmbHalls.Size = new System.Drawing.Size(200, 23);
            this.cmbHalls.TabIndex = 2;
            
            this.dtpSessionTime.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpSessionTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSessionTime.Location = new System.Drawing.Point(400, 280);
            this.dtpSessionTime.Name = "dtpSessionTime";
            this.dtpSessionTime.Size = new System.Drawing.Size(200, 23);
            this.dtpSessionTime.TabIndex = 3;
            
            this.txtPrice.Location = new System.Drawing.Point(400, 320);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 23);
            this.txtPrice.TabIndex = 4;
            
            this.btnCreate.Location = new System.Drawing.Point(650, 280);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 60);
            this.btnCreate.TabIndex = 5;
            this.btnCreate.Text = "Create Session";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            
            this.btnUpdate.Location = new System.Drawing.Point(650, 350);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 40);
            this.btnUpdate.Text = "Update Session";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            
            this.lblMovie.AutoSize = true;
            this.lblMovie.Location = new System.Drawing.Point(20, 283);
            this.lblMovie.Name = "lblMovie";
            this.lblMovie.Size = new System.Drawing.Size(43, 15);
            this.lblMovie.TabIndex = 6;
            this.lblMovie.Text = "Movie:";
             
            this.lblHall.AutoSize = true;
            this.lblHall.Location = new System.Drawing.Point(20, 323);
            this.lblHall.Name = "lblHall";
            this.lblHall.Size = new System.Drawing.Size(31, 15);
            this.lblHall.TabIndex = 7;
            this.lblHall.Text = "Hall:";
            
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(320, 283);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(36, 15);
            this.lblTime.TabIndex = 8;
            this.lblTime.Text = "Time:";
            
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(320, 323);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 15);
            this.lblPrice.TabIndex = 9;
            this.lblPrice.Text = "Price:";
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 411);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblHall);
            this.Controls.Add(this.lblMovie);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.dtpSessionTime);
            this.Controls.Add(this.cmbHalls);
            this.Controls.Add(this.cmbMovies);
            this.Controls.Add(this.dgvSessions);
            this.Name = "SessionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Sessions";
            this.Load += new System.EventHandler(this.SessionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.ComboBox cmbMovies;
        private System.Windows.Forms.ComboBox cmbHalls;
        private System.Windows.Forms.DateTimePicker dtpSessionTime;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblMovie;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblPrice;
    }
}
