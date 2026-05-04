using System;
using System.Data;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Courses : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Courses()
        {
            InitializeComponent();
            this.Load += Courses_Load;   // muhiim
        }

        // ================= FORM LOAD =================
        private void Courses_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= LOAD DATA =================
        void LoadData()
        {
            dt.Clear();
            dt.Columns.Clear();

            // ================= COLUMNS =================
            dt.Columns.Add("CourseID");
            dt.Columns.Add("CourseName");
            dt.Columns.Add("Credits");
            dt.Columns.Add("DeptID");

            // ================= SAMPLE DATA =================
            dt.Rows.Add("C101", "Math", 3, "1");
            dt.Rows.Add("C102", "English", 4, "1");
            dt.Rows.Add("C201", "Programming", 5, "2");
            dt.Rows.Add("C202", "Database", 4, "2");

            dv = new DataView(dt);

            // ================= GRID FIX =================
            tableCourse.DataSource = null;
            tableCourse.AutoGenerateColumns = true;
            tableCourse.DataSource = dv;
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dv == null) return;

            string s = txtSearch.Text.Replace("'", "''");

            dv.RowFilter =
                $"CourseID LIKE '%{s}%' OR " +
                $"CourseName LIKE '%{s}%' OR " +
                $"Credits LIKE '%{s}%' OR " +
                $"DeptID LIKE '%{s}%'";
        }

        // ================= NAVIGATION =================
      
      

        // ================= GRID CLICK =================
        private void tableCourse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnDepart_Click_1(object sender, EventArgs e)
        {
            Department D = new Department();
            D.Show();
            this.Hide();
        }

        private void BtnStd_Click(object sender, EventArgs e)
        {
            Student S = new Student();
            S.Show();
            this.Hide();
        }

        private void BtnTeacher_Click(object sender, EventArgs e)
        {
            Teacher T = new Teacher();
            T.Show();
            this.Hide();
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            Payment P = new Payment();
            P.Show();
            this.Hide();
        }

        private void BtnResult_Click(object sender, EventArgs e)
        {
            Result R = new Result();
            R.Show();
            this.Hide();
        }

        private void BtnCourse_Click(object sender, EventArgs e)
        {

        }
    }
}