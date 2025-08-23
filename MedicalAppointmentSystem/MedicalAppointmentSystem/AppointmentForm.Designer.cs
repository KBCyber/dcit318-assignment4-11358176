namespace MedicalAppointmentSystem
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox comboBoxDoctors;
        private System.Windows.Forms.ComboBox comboBoxPatients;
        private System.Windows.Forms.DateTimePicker dateTimePickerAppointment;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblNotes;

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
            comboBoxDoctors = new ComboBox();
            comboBoxPatients = new ComboBox();
            dateTimePickerAppointment = new DateTimePicker();
            txtNotes = new TextBox();
            btnSave = new Button();
            lblDoctor = new Label();
            lblPatient = new Label();
            lblDate = new Label();
            lblNotes = new Label();
            SuspendLayout();
            // 
            // comboBoxDoctors
            // 
            comboBoxDoctors.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDoctors.Location = new Point(219, 30);
            comboBoxDoctors.Name = "comboBoxDoctors";
            comboBoxDoctors.Size = new Size(200, 23);
            comboBoxDoctors.TabIndex = 1;
            // 
            // comboBoxPatients
            // 
            comboBoxPatients.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPatients.Location = new Point(219, 70);
            comboBoxPatients.Name = "comboBoxPatients";
            comboBoxPatients.Size = new Size(200, 23);
            comboBoxPatients.TabIndex = 3;
            // 
            // dateTimePickerAppointment
            // 
            dateTimePickerAppointment.Location = new Point(219, 110);
            dateTimePickerAppointment.Name = "dateTimePickerAppointment";
            dateTimePickerAppointment.Size = new Size(200, 23);
            dateTimePickerAppointment.TabIndex = 5;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(219, 150);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(200, 80);
            txtNotes.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveCaption;
            btnSave.ForeColor = SystemColors.ButtonHighlight;
            btnSave.Location = new Point(219, 250);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 8;
            btnSave.Text = "Book";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblDoctor
            // 
            lblDoctor.Location = new Point(108, 30);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(100, 23);
            lblDoctor.TabIndex = 0;
            lblDoctor.Text = "Doctor:";
            // 
            // lblPatient
            // 
            lblPatient.Location = new Point(108, 70);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(100, 23);
            lblPatient.TabIndex = 2;
            lblPatient.Text = "Patient:";
            // 
            // lblDate
            // 
            lblDate.Location = new Point(108, 110);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(100, 23);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date:";
            // 
            // lblNotes
            // 
            lblNotes.Location = new Point(108, 150);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(100, 23);
            lblNotes.TabIndex = 6;
            lblNotes.Text = "Additional Notes:";
            // 
            // AppointmentForm
            // 
            ClientSize = new Size(500, 320);
            Controls.Add(lblDoctor);
            Controls.Add(comboBoxDoctors);
            Controls.Add(lblPatient);
            Controls.Add(comboBoxPatients);
            Controls.Add(lblDate);
            Controls.Add(dateTimePickerAppointment);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Name = "AppointmentForm";
            Text = "Book Appointment";
            Load += AppointmentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}