using System;
using System.Data;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Student : Form
    {
        DataTable dt = new DataTable();
        DataView dv;

        public Student()
        {
            InitializeComponent();
            this.Load += Student_Load;
        }

        // ================= LOAD =================
        private void Student_Load(object sender, EventArgs e)
        {
            LoadData();
            AddButtons();
            tableStudent.CellClick += tableStudent_CellContentClick;
        }

        // ================= LOAD DATA =================
        void LoadData()
        {
            dt.Columns.Clear();
            dt.Rows.Clear();

            dt.Columns.Add("StdID");
            dt.Columns.Add("StdName");
            dt.Columns.Add("Phone");
            dt.Columns.Add("Sex");
            dt.Columns.Add("StdAge");
            dt.Columns.Add("StdAdress");
            dt.Columns.Add("MothersName");
            dt.Columns.Add("Emer_Call");
            dt.Columns.Add("GraduateYear");
            dt.Columns.Add("School");
            dt.Columns.Add("DeptID");

            dt.Rows.Add("1", "Ali Hassan", "0612345678", "Male", "22", "Mogadishu", "Hawo Ali", "0619999999", "2023", "Al-Imra", "1");
            dt.Rows.Add("2", "Amina Yusuf", "0611111111", "Female", "21", "Hargeisa", "Sahra Noor", "0618888888", "2022", "Al-Qalam", "2");

            dv = new DataView(dt);
            tableStudent.DataSource = dv;
        }

        // ================= BUTTONS =================
        void AddButtons()
        {
            if (!tableStudent.Columns.Contains("Update"))
            {
                DataGridViewButtonColumn b1 = new DataGridViewButtonColumn();
                b1.Name = "Update";
                b1.Text = "Update";
                b1.UseColumnTextForButtonValue = true;
                tableStudent.Columns.Add(b1);
            }

            if (!tableStudent.Columns.Contains("Delete"))
            {
                DataGridViewButtonColumn b2 = new DataGridViewButtonColumn();
                b2.Name = "Delete";
                b2.Text = "Delete";
                b2.UseColumnTextForButtonValue = true;
                tableStudent.Columns.Add(b2);
            }
        }

        // ================= SAFE GET VALUE =================
        string GetValue(DataGridViewRow row, string col)
        {
            return row.Cells[col].Value == null ? "" : row.Cells[col].Value.ToString();
        }

        // ================= ADD =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Enrolment f = new Enrolment();

            if (f.ShowDialog() == DialogResult.OK)
            {
                dt.Rows.Add(
                    f.StdID,
                    f.StdName,
                    f.Phone,
                    f.Sex,
                    f.Age,
                    f.Address,
                    f.MothersName,
                    f.EmerCall,
                    f.GraduateYear,
                    f.GetSchool(),
                    f.DeptID
                );

                MessageBox.Show("Student Added Successfully");
            }
        }

        // ================= UPDATE / DELETE =================
        
           

        private void tableStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


            // rest of your code...

            if (e.RowIndex < 0) return;

            DataGridViewRow row = tableStudent.Rows[e.RowIndex];

            // ===== UPDATE =====
            if (tableStudent.Columns[e.ColumnIndex].Name == "Update")
            {
                UpdateStudentForm f = new UpdateStudentForm();

                f.StdID = GetValue(row, "StdID");
                f.StdName = GetValue(row, "StdName");
                f.Phone = GetValue(row, "Phone");
                f.Sex = GetValue(row, "Sex");
                f.Age = GetValue(row, "StdAge");
                f.Address = GetValue(row, "StdAdress");

                f.MothersName = GetValue(row, "MothersName");
                f.EmerCall = GetValue(row, "Emer_Call");
                f.GraduateYear = GetValue(row, "GraduateYear");
                f.School = GetValue(row, "School");
                f.DeptID = GetValue(row, "DeptID");

                if (f.ShowDialog() == DialogResult.OK)
                {
                    row.Cells["StdID"].Value = f.StdID;
                    row.Cells["StdName"].Value = f.StdName;
                    row.Cells["Phone"].Value = f.Phone;
                    row.Cells["Sex"].Value = f.Sex;
                    row.Cells["StdAge"].Value = f.Age;
                    row.Cells["StdAdress"].Value = f.Address;

                    row.Cells["MothersName"].Value = f.MothersName;
                    row.Cells["Emer_Call"].Value = f.EmerCall;
                    row.Cells["GraduateYear"].Value = f.GraduateYear;
                    row.Cells["School"].Value = f.School;
                    row.Cells["DeptID"].Value = f.DeptID;

                    MessageBox.Show("Updated Successfully");
                }
            }

            // ===== DELETE =====
            if (tableStudent.Columns[e.ColumnIndex].Name == "Delete")
            {
                DialogResult x = MessageBox.Show("Delete this Student?", "Confirm", MessageBoxButtons.YesNo);

                if (x == DialogResult.Yes)
                {
                    dt.Rows.RemoveAt(e.RowIndex);
                    MessageBox.Show("Deleted Successfully");
                }
            }
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string s = txtSearch.Text.Replace("'", "''");

            dv.RowFilter =
                $"StdID LIKE '%{s}%' OR " +
                $"StdName LIKE '%{s}%' OR " +
                $"Phone LIKE '%{s}%' OR " +
                $"Sex LIKE '%{s}%' OR " +
                $"StdAge LIKE '%{s}%' OR " +
                $"StdAdress LIKE '%{s}%' OR " +
                $"MothersName LIKE '%{s}%' OR " +
                $"Emer_Call LIKE '%{s}%' OR " +
                $"GraduateYear LIKE '%{s}%' OR " +
                $"School LIKE '%{s}%' OR " +
                $"DeptID LIKE '%{s}%'";
        }

            // ================= NAVIGATION =================
        private void BtnTeacher_Click(object sender, EventArgs e)
        {
            new Teacher().Show();
            this.Hide();
        }

        private void BtnCourse_Click(object sender, EventArgs e)
        {
            new Courses().Show();
            this.Hide();
        }

        private void BtnResult_Click(object sender, EventArgs e)
        {
            new Result().Show();
            this.Hide();
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            new Payment().Show();
            this.Hide();
        }

        private void BtnDepart_Click(object sender, EventArgs e)
        {
            new Department().Show();
            this.Hide();
        }

    
    }
}
