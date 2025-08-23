using MedicalAppointmentSystem;
using System;
using System.Windows.Forms;


namespace MedicalAppointmentSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void ViewDoctors_Click(object sender, EventArgs e)
        {
            using (var f = new DoctorListForm())
                f.ShowDialog();
        }


        private void BookAppointment_Click(object sender, EventArgs e)
        {
            using (var f = new AppointmentForm())
                f.ShowDialog();
        }


        private void ManageAppointment_Click(object sender, EventArgs e)
        {
            using (var f = new ManageAppointmentsForm())
                f.ShowDialog();
        }


        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}