using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Department : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Department()
        {
            InitializeComponent();
            this.Load += Department_Load;
        }

        // ================= LOAD =================
        private void Department_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= DATA =================
        void LoadData()
        {
            dt.Columns.Clear();
            dt.Rows.Clear();

            dt.Columns.Add("DepartmentID");
            dt.Columns.Add("DepartmentName");
            dt.Columns.Add("Sex");

            dt.Rows.Add("D01", "Computer Science", "Male");
            dt.Rows.Add("D02", "Business", "Female");
            dt.Rows.Add("D03", "Accounting", "Male");
            dt.Rows.Add("D04", "Information Technology", "Female");
            dt.Rows.Add("D05", "Engineering", "Male");

            dv = new DataView(dt);
            DepartmentTable.DataSource = dv;

            DepartmentTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dv != null)
            {
                dv.RowFilter =
                    "DepartmentID LIKE '%" + txtSearch.Text + "%' OR " +
                    "DepartmentName LIKE '%" + txtSearch.Text + "%' OR " +
                    "Sex LIKE '%" + txtSearch.Text + "%'";
            }
        }

        private void BtnCourse_Click(object sender, EventArgs e)
        {

        }

        private void BtnDepart_Click(object sender, EventArgs e)
        {

        }
        // ================= NAVIGATION =================
      

        private void BtnCourse_Click_1(object sender, EventArgs e)
        {
            Courses C = new Courses();
            C.Show();
            this.Hide();
        }

        private void BtnResult_Click_1(object sender, EventArgs e)
        {
            Result R = new Result();
            R.Show();
            this.Hide();
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            Payment P = new Payment();
            P.Show();
            this.Hide();
        }

        private void BtnStd_Click(object sender, EventArgs e)
        {
            Student S=new Student();    
            S.Show();
            this.Hide();
        }

        private void BtnTeacher_Click(object sender, EventArgs e)
        {
            Teacher T = new Teacher();
            T.Show();
            this.Hide();
        }
    }
}