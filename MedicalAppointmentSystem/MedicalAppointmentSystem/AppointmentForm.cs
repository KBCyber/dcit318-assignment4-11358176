using MedicalAppointmentSystem;
//using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentForm : Form
    {
        private DataTable appointmentsTable;

        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        // Load doctors into combobox
        private void LoadDoctors()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT DoctorID, Name FROM Doctors";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbDoctors.DataSource = dt;
                    cmbDoctors.DisplayMember = "Name";
                    cmbDoctors.ValueMember = "DoctorID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message);
            }
        }

        // Book appointment
        private void BookAppointment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Enter patient name.");
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    // Insert into Patients (if not already exists, keep it simple)
                    string insertPatient = "INSERT INTO Patients (PatientName) OUTPUT INSERTED.PatientID VALUES (@name)";
                    SqlCommand cmdPatient = new SqlCommand(insertPatient, conn);
                    cmdPatient.Parameters.AddWithValue("@name", txtPatientName.Text.Trim());
                    int patientId = (int)cmdPatient.ExecuteScalar();

                    // Insert Appointment
                    string insertApp = "INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate) VALUES (@pid, @did, @date)";
                    SqlCommand cmdApp = new SqlCommand(insertApp, conn);
                    cmdApp.Parameters.AddWithValue("@pid", patientId);
                    cmdApp.Parameters.AddWithValue("@did", cmbDoctors.SelectedValue);
                    cmdApp.Parameters.AddWithValue("@date", dtpDate.Value);
                    cmdApp.ExecuteNonQuery();

                    MessageBox.Show("Appointment booked!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error booking appointment: " + ex.Message);
            }
        }

        

        
    }
}
