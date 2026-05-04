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
    public partial class Payment : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Payment()
        {
            InitializeComponent();
            this.Load += Payment_Load;
        }

        // ================= LOAD =================
        private void Payment_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= DATA =================
        void LoadData()
        {
            dt.Columns.Clear();
            dt.Rows.Clear();

            dt.Columns.Add("PaymentID");
            dt.Columns.Add("StudentID");
            dt.Columns.Add("Amount");
            dt.Columns.Add("DepartmentID");
            dt.Columns.Add("PaymentDate");
            dt.Columns.Add("PaymentStatus");

            // SAMPLE DATA
            dt.Rows.Add("P01", "S01", "100", "D01", "2026-05-01", "Paid");
            dt.Rows.Add("P02", "S02", "50", "D02", "2026-05-02", "Pending");
            dt.Rows.Add("P03", "S03", "200", "D01", "2026-05-03", "Paid");
            dt.Rows.Add("P04", "S04", "150", "D03", "2026-05-04", "Failed");

            dv = new DataView(dt);
            PaymentTable.DataSource = dv;

            PaymentTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dv != null)
            {
                dv.RowFilter =
                    "PaymentID LIKE '%" + txtSearch.Text + "%' OR " +
                    "StudentID LIKE '%" + txtSearch.Text + "%' OR " +
                    "Amount LIKE '%" + txtSearch.Text + "%' OR " +
                    "DepartmentID LIKE '%" + txtSearch.Text + "%' OR " +
                    "PaymentDate LIKE '%" + txtSearch.Text + "%' OR " +
                    "PaymentStatus LIKE '%" + txtSearch.Text + "%'";
            }
        }

        private void BtnDepart_Click(object sender, EventArgs e)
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

        private void BtnCourse_Click(object sender, EventArgs e)
        {
            Courses C = new Courses();
            C.Show();
            this.Hide();
        }

        private void BtnResult_Click(object sender, EventArgs e)
        {
            Result R = new Result();
            R.Show();
            this.Hide();
        }
    }
}