using System;
using System.Windows.Forms;

namespace StudentCabinetApp
{
    public partial class EditForm : Form
    {
        public string SNP => txtSNP.Text.Trim();
        public string GroupName => cmbGroup.Text.Trim();
        public int CourseYear => (int)numCourseYear.Value;
        public string Email => txtEmail.Text.Trim();

        // Конструктор для додавання нового студента
        public EditForm()
        {
            InitializeComponent();
            if (cmbGroup.Items.Count > 0)
                cmbGroup.SelectedIndex = 0;
        }

        // Конструктор для редагування існуючого студента
        public EditForm(string snp, string groupName, int courseYear, string email)
        {
            InitializeComponent();
            txtSNP.Text = snp;
            cmbGroup.Text = groupName;
            if (courseYear >= numCourseYear.Minimum && courseYear <= numCourseYear.Maximum)
                numCourseYear.Value = courseYear;
            txtEmail.Text = email;
        }
    }
}