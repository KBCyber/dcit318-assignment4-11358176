using MedicalAppointmentSystem;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class DoctorListForm : Form
    {
        private DataTable doctorsTable;

        public DoctorListForm()
        {
            InitializeComponent();
            this.Load += DoctorListForm_Load; // attach form load event
            txtSearch.TextChanged += txtSearch_TextChanged; // attach search event
        }

        // When the form loads, fetch all doctors
        private void DoctorListForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        // Load doctors into the DataGridView
        private void LoadDoctors(string filter = "")
        {
            try
            {
                // Use your Db helper class
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT DoctorID, Name, Specialization FROM Doctors";

                    // If search text is provided, filter by name
                    if (!string.IsNullOrEmpty(filter))
                    {
                        query += " WHERE Name LIKE @filter";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(filter))
                        {
                            cmd.Parameters.AddWithValue("@filter", "%" + filter + "%");
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        doctorsTable = new DataTable();
                        adapter.Fill(doctorsTable);

                        dgvDoctors.DataSource = doctorsTable; // bind results to grid
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message);
            }
        }

        // Search doctors as you type
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDoctors(txtSearch.Text.Trim());
        }
    }
}
