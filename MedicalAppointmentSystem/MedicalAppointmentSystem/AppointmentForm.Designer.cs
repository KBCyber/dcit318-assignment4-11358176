namespace MedicalAppointmentSystem
{
    partial class AppointmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbDoctors = new ComboBox();
            dtpDate = new DateTimePicker();
            txtPatientName = new TextBox();
            BookAppointment = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // cmbDoctors
            // 
            cmbDoctors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbDoctors.FormattingEnabled = true;
            cmbDoctors.Location = new Point(277, 149);
            cmbDoctors.Name = "cmbDoctors";
            cmbDoctors.Size = new Size(390, 23);
            cmbDoctors.TabIndex = 0;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(277, 200);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(215, 23);
            dtpDate.TabIndex = 1;
            // 
            // txtPatientName
            // 
            txtPatientName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPatientName.Location = new Point(277, 96);
            txtPatientName.Name = "txtPatientName";
            txtPatientName.Size = new Size(390, 23);
            txtPatientName.TabIndex = 2;
            // 
            // BookAppointment
            // 
            BookAppointment.Location = new Point(277, 275);
            BookAppointment.Name = "BookAppointment";
            BookAppointment.Size = new Size(255, 60);
            BookAppointment.TabIndex = 3;
            BookAppointment.Text = "Book Appointment";
            BookAppointment.UseVisualStyleBackColor = true;
            BookAppointment.Click += BookAppointment_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(331, 36);
            label1.Name = "label1";
            label1.Size = new Size(124, 15);
            label1.TabIndex = 4;
            label1.Text = "Book an Appointment";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(137, 99);
            label2.Name = "label2";
            label2.Size = new Size(117, 15);
            label2.TabIndex = 5;
            label2.Text = "Enter your fullname: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(137, 206);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 6;
            label3.Text = "Pick a date: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(137, 152);
            label4.Name = "label4";
            label4.Size = new Size(91, 15);
            label4.TabIndex = 7;
            label4.Text = "Select a doctor: ";
            // 
            // AppointmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BookAppointment);
            Controls.Add(txtPatientName);
            Controls.Add(dtpDate);
            Controls.Add(cmbDoctors);
            Name = "AppointmentForm";
            Text = "Appointment";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbDoctors;
        private DateTimePicker dtpDate;
        private TextBox txtPatientName;
        private Button BookAppointment;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}