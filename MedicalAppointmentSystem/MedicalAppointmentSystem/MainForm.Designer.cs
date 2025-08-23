using System;

namespace MedicalAppointmentSystem
{
    partial class MainForm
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
            btnDoctors = new Button();
            btnBook = new Button();
            btnManage = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnDoctors
            // 
            btnDoctors.BackColor = SystemColors.ActiveCaption;
            btnDoctors.ForeColor = SystemColors.ButtonHighlight;
            btnDoctors.Location = new Point(28, 162);
            btnDoctors.Margin = new Padding(2);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(175, 77);
            btnDoctors.TabIndex = 0;
            btnDoctors.Text = "View Doctors";
            btnDoctors.UseVisualStyleBackColor = false;
            btnDoctors.Click += btnDoctors_Click;
            // 
            // btnBook
            // 
            btnBook.BackColor = SystemColors.ActiveCaption;
            btnBook.ForeColor = SystemColors.ButtonHighlight;
            btnBook.Location = new Point(253, 162);
            btnBook.Margin = new Padding(2);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(175, 77);
            btnBook.TabIndex = 1;
            btnBook.Text = "Book Appointment";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // btnManage
            // 
            btnManage.BackColor = SystemColors.ActiveCaption;
            btnManage.ForeColor = SystemColors.ButtonHighlight;
            btnManage.Location = new Point(480, 162);
            btnManage.Margin = new Padding(2);
            btnManage.Name = "btnManage";
            btnManage.Size = new Size(175, 77);
            btnManage.TabIndex = 2;
            btnManage.Text = "Manage Appointments";
            btnManage.UseVisualStyleBackColor = false;
            btnManage.Click += btnManage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 21);
            label1.Name = "label1";
            label1.Size = new Size(319, 75);
            label1.TabIndex = 3;
            label1.Text = "=======================================\r\n\r\nWelcome To the St. Augustine Clinic Management System\r\n\r\n=======================================\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 422);
            Controls.Add(label1);
            Controls.Add(btnManage);
            Controls.Add(btnBook);
            Controls.Add(btnDoctors);
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "St. Augustine Clinic";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }


        #endregion

        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnManage;
        private void btnDoctors_Click(object sender, EventArgs e)
        {
            DoctorListForm doctorForm = new DoctorListForm();
            doctorForm.ShowDialog();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            AppointmentForm appointmentForm = new AppointmentForm();
            appointmentForm.ShowDialog();
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            ManageAppointmentsForm manageForm = new ManageAppointmentsForm();
            manageForm.ShowDialog();
        }
        private Label label1;
    }
}