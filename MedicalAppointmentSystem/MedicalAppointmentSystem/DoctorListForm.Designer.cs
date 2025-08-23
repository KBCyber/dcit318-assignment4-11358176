namespace MedicalAppointmentSystem
{
    partial class DoctorListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewDoctors;
        private System.Windows.Forms.Button btnLoadDoctors;

        private void InitializeComponent()
        {
            dataGridViewDoctors = new DataGridView();
            btnLoadDoctors = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDoctors).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewDoctors
            // 
            dataGridViewDoctors.BackgroundColor = SystemColors.ControlLight;
            dataGridViewDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDoctors.Location = new Point(26, 75);
            dataGridViewDoctors.Margin = new Padding(2);
            dataGridViewDoctors.Name = "dataGridViewDoctors";
            dataGridViewDoctors.RowHeadersWidth = 51;
            dataGridViewDoctors.RowTemplate.Height = 24;
            dataGridViewDoctors.Size = new Size(560, 234);
            dataGridViewDoctors.TabIndex = 0;
            // 
            // btnLoadDoctors
            // 
            btnLoadDoctors.BackColor = SystemColors.ActiveCaption;
            btnLoadDoctors.ForeColor = SystemColors.ButtonHighlight;
            btnLoadDoctors.Location = new Point(223, 23);
            btnLoadDoctors.Margin = new Padding(2);
            btnLoadDoctors.Name = "btnLoadDoctors";
            btnLoadDoctors.Size = new Size(131, 37);
            btnLoadDoctors.TabIndex = 1;
            btnLoadDoctors.Text = "Load Doctors";
            btnLoadDoctors.UseVisualStyleBackColor = false;
            btnLoadDoctors.Click += btnLoadDoctors_Click;
            // 
            // DoctorListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 321);
            Controls.Add(btnLoadDoctors);
            Controls.Add(dataGridViewDoctors);
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DoctorListForm";
            Text = "Doctors";
            Load += DoctorListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDoctors).EndInit();
            ResumeLayout(false);

        }
    }
}