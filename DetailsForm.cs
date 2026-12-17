using System;
using System.Windows.Forms;

namespace StudentCabinetApp
{
    public partial class DetailsForm : Form
    {
        public DetailsForm()
        {
            InitializeComponent();
        }

        // Завантаження пов'язаних таблиць при відкритті вікна деталей
        private void DetailsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.disciplinesTableAdapter.Fill(this.studentCabinetDBDataSet.Disciplines);
                this.selectionsTableAdapter.Fill(this.studentCabinetDBDataSet.Selections);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження пов'язаних даних: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обробник дискети у верхньому навігаторі
        private void disciplinesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            SaveDetails();
        }

        // Кнопка підтвердження змін внизу форми
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Зберегти всі внесені зміни?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SaveDetails();
            }
        }

        // Метод фіксації змін у пов'язаних таблицях
        private void SaveDetails()
        {
            try
            {
                this.Validate();
                this.disciplinesBindingSource.EndEdit();
                this.selectionsBindingSource.EndEdit();

                this.tableAdapterManager.UpdateAll(this.studentCabinetDBDataSet);
                MessageBox.Show("Дані успішно збережено!", "Успіх",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}