using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class DoctorListForm : Form
    {
        private readonly string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Rhoda_Lee\\Documents\\MedicalDB.mdf;Integrated Security=True;Connect Timeout=30";

        public DoctorListForm()
        {
            InitializeComponent();
        }

        private void btnLoadDoctors_Click(object sender, EventArgs e)
        {
            try
            {
                using SqlConnection conn = new(connectionString);
                conn.Open();
                string query = "SELECT DoctorID, FullName, Specialty, Availability FROM dbo.Doctors";
                SqlCommand cmd = new(query, conn);
                SqlDataAdapter adapter = new(cmd);

                DataTable dt = new();
                adapter.Fill(dt);

                dataGridViewDoctors.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message);
            }
        }

        private void DoctorListForm_Load(object sender, EventArgs e)
        {

        }
    }
}