namespace MedicalAppointmentSystem
{
    partial class ManageAppointmentsForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvAppointments = new DataGridView();
            btnDeleteAppointment = new Button();
            lblAppointments = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAppointments.BackgroundColor = SystemColors.ControlLight;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(12, 80);
            dgvAppointments.Margin = new Padding(3, 2, 3, 2);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.RowTemplate.Height = 29;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(823, 225);
            dgvAppointments.TabIndex = 0;
            // 
            // btnDeleteAppointment
            // 
            btnDeleteAppointment.BackColor = SystemColors.ActiveCaption;
            btnDeleteAppointment.ForeColor = SystemColors.ButtonHighlight;
            btnDeleteAppointment.Location = new Point(348, 330);
            btnDeleteAppointment.Margin = new Padding(3, 2, 3, 2);
            btnDeleteAppointment.Name = "btnDeleteAppointment";
            btnDeleteAppointment.Size = new Size(158, 30);
            btnDeleteAppointment.TabIndex = 1;
            btnDeleteAppointment.Text = "Delete Appointment";
            btnDeleteAppointment.UseVisualStyleBackColor = false;
            btnDeleteAppointment.Click += btnDeleteAppointment_Click;
            // 
            // lblAppointments
            // 
            lblAppointments.AutoSize = true;
            lblAppointments.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAppointments.ForeColor = SystemColors.ControlDarkDark;
            lblAppointments.Location = new Point(336, 23);
            lblAppointments.Name = "lblAppointments";
            lblAppointments.Size = new Size(181, 21);
            lblAppointments.TabIndex = 2;
            lblAppointments.Text = "Booked Appointments";
            // 
            // ManageAppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(847, 402);
            Controls.Add(lblAppointments);
            Controls.Add(btnDeleteAppointment);
            Controls.Add(dgvAppointments);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ManageAppointmentsForm";
            Text = "Manage Appointments";
            Load += ManageAppointmentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Button btnDeleteAppointment;
        private System.Windows.Forms.Label lblAppointments;
    }
}
