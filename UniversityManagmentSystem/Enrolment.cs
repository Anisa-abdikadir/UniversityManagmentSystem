using System;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class Enrolment : Form
    {
        public string StdID { get; set; }
        public string StdName { get; set; }
        public string Phone { get; set; }
        public string Sex { get; set; }
        public string Age { get; set; }
        public string Address { get; set; }
        public string MothersName { get; set; }
        public string EmerCall { get; set; }
        public string GraduateYear { get; set; }
        private string school;

        public string GetSchool()
        {
            return school;
        }

        public void SetSchool(string value)
        {
            school = value;
        }

        public string DeptID { get; set; }
        private string courseID;

        public string GetCourseID()
        {
            return courseID;
        }

        public void SetCourseID(string value)
        {
            courseID = value;
        }

        public string EnrollmentDate { get; set; }

        public Enrolment()
        {
            InitializeComponent();
            this.Load += Enrolment_Load;
        }

        private void Enrolment_Load(object sender, EventArgs e)
        {
            txtID.Text = StdID;
            txtID.Enabled = false;

            txtEnrollDate.Text = DateTime.Now.ToShortDateString();
            txtEnrollDate.Enabled = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            StdName = txtName.Text;
            Phone = txtPhone.Text;        // ✔ FIXED
            Address = txtAddress.Text;    // ✔ FIXED
            Age = txtAge.Text;
            MothersName = txtMother.Text;
            EmerCall = txtEmerCall.Text;
            GraduateYear = txtGraduate.Text;
            SetSchool(txtSchool.Text);
            DeptID = txtDeptID.Text;
            SetCourseID(txtCourseID.Text);
            EnrollmentDate = txtEnrollDate.Text;
            Sex = rbMale.Checked ? "Male" : "Female";

            MessageBox.Show("Student Added Successfully");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        bool ValidateForm()
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Student Name required");
                txtName.Focus();
                return false;
            }

            if (txtPhone.Text.Trim() == "" || !long.TryParse(txtPhone.Text, out _))
            {
                MessageBox.Show("Valid Phone required");
                txtPhone.Focus();
                return false;
            }

            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Select Gender");
                return false;
            }

            if (txtAge.Text.Trim() == "" || !int.TryParse(txtAge.Text, out int age) || age < 15)
            {
                MessageBox.Show("Valid Age required (15+)");
                txtAge.Focus();
                return false;
            }

            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Address required");
                txtAddress.Focus();
                return false;
            }

            if (txtMother.Text.Trim() == "")
            {
                MessageBox.Show("Mother Name required");
                txtMother.Focus();
                return false;
            }

            if (txtEmerCall.Text.Trim() == "" || !long.TryParse(txtEmerCall.Text, out _))
            {
                MessageBox.Show("Valid Emergency Call required");
                txtEmerCall.Focus();
                return false;
            }

            if (txtGraduate.Text.Trim() == "" || !int.TryParse(txtGraduate.Text, out _))
            {
                MessageBox.Show("Graduate Year required");
                txtGraduate.Focus();
                return false;
            }

            if (txtSchool.Text.Trim() == "")
            {
                MessageBox.Show("School required");
                txtSchool.Focus();
                return false;
            }

            if (txtDeptID.Text.Trim() == "" || !int.TryParse(txtDeptID.Text, out _))
            {
                MessageBox.Show("Valid Department ID required");
                txtDeptID.Focus();
                return false;
            }

            if (txtCourseID.Text.Trim() == "" || !int.TryParse(txtCourseID.Text, out _))
            {
                MessageBox.Show("Valid Course ID required");
                txtCourseID.Focus();
                return false;
            }

            return true;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);
        private void txtAge_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);
        private void txtEmerCall_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);
        private void txtGraduate_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);
        private void txtDeptID_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);
        private void txtCourseID_KeyPress(object sender, KeyPressEventArgs e) => NumberOnly(e);

        void NumberOnly(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Numbers only allowed");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}