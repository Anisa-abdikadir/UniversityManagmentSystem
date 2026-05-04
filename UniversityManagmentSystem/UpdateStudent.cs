using System;
using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public partial class UpdateStudentForm : Form
    {
        public string StdID;
        public string StdName;
        public string Phone;
        public string Sex;
        public string Age;
        public string Address;

        public string MothersName { get; internal set; }
        public string EmerCall { get; internal set; }
        public string GraduateYear { get; internal set; }
        public string School { get; internal set; }
        public string DeptID { get; internal set; }

        public UpdateStudentForm()
        {
            InitializeComponent();
            this.Load += UpdateStudentForm_Load;
        }

        // ================= LOAD =================
        private void UpdateStudentForm_Load(object sender, EventArgs e)
        {
            txtID.Text = StdID;
            txtName.Text = StdName;
            txtPhone.Text = Phone;
            txtAge.Text = Age;
            txtAddress.Text = Address;

            rbMale.Checked = Sex == "Male";
            rbFemale.Checked = Sex == "Female";
        }

        // ================= SAVE =================
        private void btnSave_Click(object sender, EventArgs e)
        {
            StdID = txtID.Text;
            StdName = txtName.Text;
            Phone = txtPhone.Text;
            Age = txtAge.Text;
            Address = txtAddress.Text;
            Sex = rbMale.Checked ? "Male" : "Female";

            MessageBox.Show("Student updated successfully");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ================= CANCEL =================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}