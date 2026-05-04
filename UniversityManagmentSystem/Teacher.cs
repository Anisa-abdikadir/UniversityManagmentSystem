using System;
using System.Data;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Teacher : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Teacher()
        {
            InitializeComponent();
            this.Load += Teacher_Load;
        }

        // ================= FORM LOAD =================
        private void Teacher_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ================= LOAD TABLE DATA =================
        void LoadData()
        {
            dt.Columns.Clear();
            dt.Rows.Clear();

            dt.Columns.Add("TeacherID");
            dt.Columns.Add("TeacherName");
            dt.Columns.Add("TeacherPhone");
            dt.Columns.Add("DepartID");
            dt.Columns.Add("CourseID");

            // ================= SAMPLE DATA =================
            dt.Rows.Add("1", "Ahmed Ali", "0612345678", "1", "C101");
            dt.Rows.Add("2", "Sahra Hassan", "0611111111", "1", "C102");
            dt.Rows.Add("3", "Mohamed Noor", "0619999999", "2", "C201");
            dt.Rows.Add("4", "Hodan Yusuf", "0617777777", "2", "C202");

            dv = new DataView(dt);

            tableTeacher.AutoGenerateColumns = true;
            tableTeacher.DataSource = dv;
        }

        // ================= AUTO ID =================
        private string GenerateAutoID()
        {
            if (dt.Rows.Count == 0)
                return "1";

            int max = 0;

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["TeacherID"]);
                if (id > max)
                    max = id;
            }

            return (max + 1).ToString();
        }

        // ================= INSERT TEACHER =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Enrolment f = new Enrolment();

            f.TeacherID = GenerateAutoID();

            if (f.ShowDialog() == DialogResult.OK)
            {
                dt.Rows.Add(
                    f.TeacherID,
                    f.TeacherName,
                    f.TeacherPhone,
                    f.DepartID,
                    f.GetCourseID()
                );

                MessageBox.Show("Teacher Inserted Successfully");
            }
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dv == null) return;

            string s = txtSearch.Text.Replace("'", "''");

            dv.RowFilter =
                $"TeacherID LIKE '%{s}%' OR " +
                $"TeacherName LIKE '%{s}%' OR " +
                $"TeacherPhone LIKE '%{s}%' OR " +
                $"DepartID LIKE '%{s}%' OR " +
                $"CourseID LIKE '%{s}%'";
        }

        // ================= NAVIGATION =================
        private void BtnStd_Click(object sender, EventArgs e)
        {
            Student S = new Student();
            S.Show();
            this.Hide();
        }

        private void BtnDepart_Click(object sender, EventArgs e)
        {
            Department D = new Department();
            D.Show();
            this.Hide();
        }

        private void BtnTeacher_Click_1(object sender, EventArgs e)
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

        private void BtnPay_Click(object sender, EventArgs e)
        {
            Payment P = new Payment();
            P.Show();
            this.Hide();
        }

       

        private void tableTeacher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnResult_Click_1(object sender, EventArgs e)
        {
            Result R = new Result();
            R.Show();
            this.Hide();

        }
    }
}