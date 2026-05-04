using System.Windows.Forms;

namespace UniversityManagmentSystem
{
    public static class Navigator
    {
        public static void Open(Form currentForm, Form nextForm)
        {
            nextForm.StartPosition = FormStartPosition.CenterScreen;
            nextForm.Show();
            currentForm.Hide();
        }
    }
}