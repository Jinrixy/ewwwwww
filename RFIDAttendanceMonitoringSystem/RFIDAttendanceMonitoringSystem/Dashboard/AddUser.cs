using RFIDAttendanceMonitoringSystem.Dashboard.database_connector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RFIDAttendanceMonitoringSystem.Dashboard
{
    public partial class AddUser : Form

    {
        public static DatabaseConnector connector = new DatabaseConnector();
        public string connectionString = connector.GetConnection();

        public AddUser()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public void SaveuserRecord()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SaveUserRecords", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("user_id", tbUserID.Text.ToString());
                    command.Parameters.AddWithValue("first_name", tbFirstName.Text.ToString());
                    command.Parameters.AddWithValue("middle_name", tbMiddleName.Text.ToString());
                    command.Parameters.AddWithValue("last_name", tbLastName.Text.ToString());


                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("User Record Save Succesfully");
                }

            }
            catch (Exception)
            {

            }
    }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveuserRecord();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddUser_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

    