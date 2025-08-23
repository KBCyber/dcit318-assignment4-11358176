using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class ManageAppointmentsForm : Form
    {
        private readonly string connectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Rhoda_Lee\\Documents\\MedicalDB.mdf;Integrated Security=True;Connect Timeout=30";

        public ManageAppointmentsForm()
        {
            InitializeComponent();
        }

        private void ManageAppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();
            string query = @"SELECT a.AppointmentID, 
                                    d.FullName AS Doctor, 
                                    p.FullName AS Patient, 
                                    a.AppointmentDate, 
                                    a.Notes
                             FROM Appointments a
                             INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                             INNER JOIN Patients p ON a.PatientID = p.PatientID";

            SqlDataAdapter da = new(query, conn);
            DataTable dt = new();
            da.Fill(dt);

            dgvAppointments.DataSource = dt;
        }

        private void btnDeleteAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["AppointmentID"].Value);

                using SqlConnection conn = new(connectionString);
                conn.Open();
                string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";
                SqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@AppointmentID", appointmentId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment deleted successfully!");
                LoadAppointments(); // Refresh list
            }
            else
            {
                MessageBox.Show("Please select an appointment to delete.");
            }
        }
    }
}
