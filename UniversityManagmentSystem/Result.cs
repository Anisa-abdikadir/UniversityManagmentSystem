using System;
using System.Data;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Result : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Result()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void Result_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= LOAD DATA =================
        void LoadData()
        {
            dt.Columns.Clear();
            dt.Rows.Clear();

            dt.Columns.Add("DeptID");
            dt.Columns.Add("StdID");
            dt.Columns.Add("StdName");
            dt.Columns.Add("C1");
            dt.Columns.Add("C2");
            dt.Columns.Add("C3");
            dt.Columns.Add("C4");
            dt.Columns.Add("C5");
            dt.Columns.Add("Score");

            // ================= SAMPLE DATA =================
            dt.Rows.Add("1", "101", "Ali Hassan", 80, 75, 70, 85, 90, 80);
            dt.Rows.Add("1", "102", "Amina Yusuf", 70, 65, 60, 75, 80, 70);
            dt.Rows.Add("2", "103", "Hassan Ali", 90, 85, 88, 92, 95, 90);
            dt.Rows.Add("2", "104", "Fatima Noor", 60, 70, 65, 68, 72, 67);

            dv = new DataView(dt);

            // 🔥 IMPORTANT: no manual columns
            ResultTable.AutoGenerateColumns = true;
            ResultTable.DataSource = dv;
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string s = txtSearch.Text.Replace("'", "''");

            dv.RowFilter =
                $"DeptID LIKE '%{s}%' OR " +
                $"StdID LIKE '%{s}%' OR " +
                $"StdName LIKE '%{s}%' OR " +
                $"C1 LIKE '%{s}%' OR " +
                $"C2 LIKE '%{s}%' OR " +
                $"C3 LIKE '%{s}%' OR " +
                $"C4 LIKE '%{s}%' OR " +
                $"C5 LIKE '%{s}%' OR " +
                $"Score LIKE '%{s}%'";
        }

        // ================= NAVIGATION =================
        // ================= NAVIGATION =================
        // ================= NAVIGATION =================
        private void BtnStd_Click_1(object sender, EventArgs e)
        {
            Student S = new Student();
            S.Show();
            this.Hide();
        }

        private void BtnCourse_Click_2(object sender, EventArgs e)
        {
            Courses C = new Courses();
            C.Show();
            this.Hide();
        }

        private void BtnTeacher_Click(object sender, EventArgs e)
        {
            Teacher T = new Teacher();
            T.Show();
            this.Hide();
        }

        private void BtnDepart_Click(object sender, EventArgs e)
        {
            Department D = new Department();
            D.Show();
            this.Hide();
        }

        private void BtnPay_Click_1(object sender, EventArgs e)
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

        private void tableTeacher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnDepart_Click_1(object sender, EventArgs e)
        {

        }
    }
}