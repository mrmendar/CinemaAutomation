namespace CinemaAutomation.Forms
{
    partial class TicketForm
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
            cmbSessions = new ComboBox();
            pnlSeats = new FlowLayoutPanel();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            btnBuy = new Button();
            lblSession = new Label();
            lblSelectedSeat = new Label();
            lblSelectedSeatValue = new Label();
            pbMoviePoster = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbMoviePoster).BeginInit();
            SuspendLayout();
            // 
            // cmbSessions
            // 
            cmbSessions.FormattingEnabled = true;
            cmbSessions.Location = new Point(114, 27);
            cmbSessions.Margin = new Padding(3, 4, 3, 4);
            cmbSessions.Name = "cmbSessions";
            cmbSessions.Size = new Size(342, 28);
            cmbSessions.TabIndex = 0;
            cmbSessions.SelectedIndexChanged += cmbSessions_SelectedIndexChanged;
            // 
            // pnlSeats
            // 
            pnlSeats.AutoScroll = true;
            pnlSeats.BorderStyle = BorderStyle.FixedSingle;
            pnlSeats.Location = new Point(23, 80);
            pnlSeats.Margin = new Padding(3, 4, 3, 4);
            pnlSeats.Name = "pnlSeats";
            pnlSeats.Size = new Size(571, 399);
            pnlSeats.TabIndex = 1;
            pnlSeats.Paint += pnlSeats_Paint;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(617, 80);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(119, 20);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "Customer Name:";
            // 
            // cmbCustomer
            // 
            cmbCustomer.Location = new Point(617, 107);
            cmbCustomer.Margin = new Padding(3, 4, 3, 4);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(228, 28);
            cmbCustomer.TabIndex = 3;
            // 
            // btnBuy
            // 
            btnBuy.Location = new Point(617, 200);
            btnBuy.Margin = new Padding(3, 4, 3, 4);
            btnBuy.Name = "btnBuy";
            btnBuy.Size = new Size(229, 67);
            btnBuy.TabIndex = 4;
            btnBuy.Text = "Buy Ticket";
            btnBuy.UseVisualStyleBackColor = true;
            btnBuy.Click += btnBuy_Click;
            // 
            // lblSession
            // 
            lblSession.AutoSize = true;
            lblSession.Location = new Point(23, 31);
            lblSession.Name = "lblSession";
            lblSession.Size = new Size(61, 20);
            lblSession.TabIndex = 5;
            lblSession.Text = "Session:";
            // 
            // lblSelectedSeat
            // 
            lblSelectedSeat.AutoSize = true;
            lblSelectedSeat.Location = new Point(617, 160);
            lblSelectedSeat.Name = "lblSelectedSeat";
            lblSelectedSeat.Size = new Size(102, 20);
            lblSelectedSeat.TabIndex = 6;
            lblSelectedSeat.Text = "Selected Seat:";
            // 
            // lblSelectedSeatValue
            // 
            lblSelectedSeatValue.AutoSize = true;
            lblSelectedSeatValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectedSeatValue.Location = new Point(731, 160);
            lblSelectedSeatValue.Name = "lblSelectedSeatValue";
            lblSelectedSeatValue.Size = new Size(47, 20);
            lblSelectedSeatValue.TabIndex = 7;
            lblSelectedSeatValue.Text = "None";
            // 
            // pbMoviePoster
            // 
            pbMoviePoster.Location = new Point(617, 347);
            pbMoviePoster.Margin = new Padding(3, 4, 3, 4);
            pbMoviePoster.Name = "pbMoviePoster";
            pbMoviePoster.Size = new Size(229, 400);
            pbMoviePoster.SizeMode = PictureBoxSizeMode.Zoom;
            pbMoviePoster.TabIndex = 8;
            pbMoviePoster.TabStop = false;
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 748);
            Controls.Add(pbMoviePoster);
            Controls.Add(lblSelectedSeatValue);
            Controls.Add(lblSelectedSeat);
            Controls.Add(lblSession);
            Controls.Add(btnBuy);
            Controls.Add(cmbCustomer);
            Controls.Add(lblCustomer);
            Controls.Add(pnlSeats);
            Controls.Add(cmbSessions);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TicketForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sell Tickets";
            Load += TicketForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbMoviePoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbSessions;
        private System.Windows.Forms.FlowLayoutPanel pnlSeats;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Button btnBuy;
        private System.Windows.Forms.Label lblSession;
        private System.Windows.Forms.Label lblSelectedSeat;
        private System.Windows.Forms.Label lblSelectedSeatValue;
        private System.Windows.Forms.PictureBox pbMoviePoster;
    }
}
