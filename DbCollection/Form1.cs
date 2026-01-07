using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Net;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
namespace DbCollection
{
    public partial class Form1 : Form
    {
        string s = @"Data Source=REDOAN-HP-LAPTO\SQLEXPRESS;
Initial Catalog=infoTable;
Integrated Security=True;
TrustServerCertificate=True;";
        public Form1()
        {
            InitializeComponent();
        }

        private SqlConnection Connect()
        {
            SqlConnection conn = new SqlConnection(s);
            conn.Open();
            return conn;
        }

        private void InsertDoctorInfo()
        {
            SqlConnection conn = Connect();
            string name = "Seyam";
            int age = 22;
            string gender = "Male";

            //string query = "Insert into Doctor (Name,Email,DOB,Gender,Speciality,Dept,Address) values('Dr.Faria Ahmed','faria@gmail.com','1998-12-12','Female','MBBS,FCPS','Cardilogy','abcdefghijk')";
            string query = "Insert into InfoData (Name,Age,Gender) values(@name,@age,@gender)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = nameField.Text;
            string age = ageText.Text;
            string gender;

            //if (comboBox.SelectedItem.ToString() == "Male")
            //{
            //    gender = "Male";
            //}
            //else {
            //    gender = "Female";
            //}
            InsertDoctorInfo();


            //SqlConnection conn = Connect();



        }
    }
}
