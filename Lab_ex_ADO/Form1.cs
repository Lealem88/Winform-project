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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;


namespace Lab_ex_ADO
{
    public partial class Form1 : Form
    {

        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds = new DataSet();
        BindingSource bs = new BindingSource();
        string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=StudentsDb;Integrated Security=True;TrustServerCertificate=True";


        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            con = new SqlConnection(cs);
            da = new SqlDataAdapter("Select * FROM Users", con);
            ds.Clear();
            da.Fill(ds);
            bs.DataSource = ds.Tables[0];
            dataGridView1.DataSource = bs;
            txtID.DataBindings.Clear();
            txtFirstName.DataBindings.Clear();
            txtFatherName.DataBindings.Clear();

            txtID.DataBindings.Add("Text", bs, "ID");
            txtFirstName.DataBindings.Add("Text", bs, "FirstName");
            txtFatherName.DataBindings.Add("Text", bs, "FatherName");
            UpdateStatus();
        }

        private void UpdateStatus() { 
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                lblStatus.Text = "No Records";
            }
            dataGridView1.ClearSelection();
            if (bs.Position >= 0 && bs.Position < dataGridView1.Rows.Count)
            {
                dataGridView1.Rows[bs.Position].Selected = true;
                lblStatus.Text = $"Record {bs.Position + 1} of {ds.Tables[0].Rows.Count}";
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using(var conn = new SqlConnection(cs))
            using(var cmd = new SqlCommand("Insert into Users (ID, FirstName,FatherName, Department) values (@Id,@FirstName,@FatherName, @Department)", conn))
            {
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtID.Text));
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text);
                cmd.Parameters.AddWithValue("@Department", txtDepartment.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(cs))
            using(var cmd = new SqlCommand("Update Users set FirstName=@FirstName, FatherName=@FatherName, Department=@Department where ID=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtID.Text));
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@FatherName", txtFatherName.Text);
                cmd.Parameters.AddWithValue("@Department", txtDepartment.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand("Delete from Users where ID=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtID.Text));
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            bs.MoveFirst();
            UpdateStatus();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            bs.MoveNext();
            UpdateStatus();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            bs.MovePrevious();
            UpdateStatus();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            bs.MoveLast();
            UpdateStatus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
