namespace MedicalAppointmentSystem
{
    partial class MainForm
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
            label1 = new Label();
            label2 = new Label();
            ViewDoctors = new Button();
            BookAppointment = new Button();
            ManageAppointment = new Button();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(167, 24);
            label1.Name = "label1";
            label1.Size = new Size(389, 15);
            label1.TabIndex = 0;
            label1.Text = "------------------Welcome to LawCindy Medical Center------------------";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 108);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 1;
            label2.Text = "Our Doctors";
            // 
            // ViewDoctors
            // 
            ViewDoctors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ViewDoctors.Location = new Point(47, 143);
            ViewDoctors.Name = "ViewDoctors";
            ViewDoctors.Size = new Size(149, 122);
            ViewDoctors.TabIndex = 2;
            ViewDoctors.Text = "View Doctors";
            ViewDoctors.UseVisualStyleBackColor = true;
            ViewDoctors.Click += ViewDoctors_Click;
            // 
            // BookAppointment
            // 
            BookAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            BookAppointment.Location = new Point(284, 143);
            BookAppointment.Name = "BookAppointment";
            BookAppointment.Size = new Size(149, 122);
            BookAppointment.TabIndex = 3;
            BookAppointment.Text = "Book Appointment";
            BookAppointment.UseVisualStyleBackColor = true;
            BookAppointment.Click += BookAppointment_Click;
            // 
            // ManageAppointment
            // 
            ManageAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ManageAppointment.Location = new Point(511, 143);
            ManageAppointment.Name = "ManageAppointment";
            ManageAppointment.Size = new Size(149, 122);
            ManageAppointment.TabIndex = 4;
            ManageAppointment.Text = "Manage Appointment";
            ManageAppointment.UseVisualStyleBackColor = true;
            ManageAppointment.Click += ManageAppointment_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(259, 108);
            label3.Name = "label3";
            label3.Size = new Size(200, 15);
            label3.TabIndex = 5;
            label3.Text = "Make an Appointment with a Doctor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(528, 108);
            label4.Name = "label4";
            label4.Size = new Size(110, 15);
            label4.TabIndex = 6;
            label4.Text = "Your Appointments";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 425);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(ManageAppointment);
            Controls.Add(BookAppointment);
            Controls.Add(ViewDoctors);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button ViewDoctors;
        private Button BookAppointment;
        private Button ManageAppointment;
        private Label label3;
        private Label label4;
    }
}
