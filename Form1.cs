using System;
using System.Windows.Forms;

namespace StudentCabinetApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Завантаження даних при відкритті головної форми
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Заповнюємо таблиці даними з бази через відповідні адаптери
                this.disciplinesTableAdapter.Fill(this.studentCabinetDBDataSet.Disciplines);
                this.studentsTableAdapter.Fill(this.studentCabinetDBDataSet.Students);
                this.selectionsTableAdapter.Fill(this.studentCabinetDBDataSet.Selections);

                // За замовчуванням одразу відкриваємо першу таблицю — Дисципліни
                SwitchTable(disciplinesBindingSource, "Дисципліни");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення або завантаження даних: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Допоміжний метод для безпечного перейменування стовпців
        private void SetColHeader(string colName, string newTitle)
        {
            foreach (DataGridViewColumn col in disciplinesDataGridView.Columns)
            {
                if (col.DataPropertyName.Equals(colName, StringComparison.OrdinalIgnoreCase) ||
                    col.Name.Equals(colName, StringComparison.OrdinalIgnoreCase))
                {
                    col.HeaderText = newTitle;
                    break;
                }
            }
        }

        // Перемикання таблиць з повним перестворенням стовпців
        private void SwitchTable(BindingSource bs, string title)
        {
            // Скидаємо прив'язку та очищаємо старі стовпці від попередньої сутності
            disciplinesDataGridView.DataSource = null;
            disciplinesDataGridView.Columns.Clear();
            disciplinesDataGridView.AutoGenerateColumns = true;

            // Прив'язуємо обране джерело даних і навігатор
            disciplinesDataGridView.DataSource = bs;
            disciplinesBindingNavigator.BindingSource = bs;
            label1.Text = title;

            // Задаємо зрозумілі заголовки колонок українською мовою
            if (title == "Дисципліни")
            {
                SetColHeader("discipline_id", "Код");
                SetColHeader("title", "Назва дисципліни");
                SetColHeader("teacher", "Викладач");
                SetColHeader("credits", "Кредити");
                SetColHeader("max_seats", "Місць");
                SetColHeader("department", "Кафедра");
            }
            else if (title == "Студенти")
            {
                SetColHeader("student_id", "Код");
                SetColHeader("SNP", "ПІБ студента");
                SetColHeader("group_name", "Група");
                SetColHeader("course_year", "Курс");
                SetColHeader("email", "Ел. пошта");
            }
            else if (title == "Заяви на вибір")
            {
                SetColHeader("selection_id", "Код заяви");
                SetColHeader("student_id", "Код студента");
                SetColHeader("discipline_id", "Код дисципліни");
                SetColHeader("selection_date", "Дата вибору");
                SetColHeader("priority", "Пріоритет");
                SetColHeader("status", "Статус");
            }
        }        // Обробники пунктів меню для перемикання між сутностями
        private void дисципліниToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SwitchTable(disciplinesBindingSource, "Дисципліни");
        }

        private void студентиToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SwitchTable(studentsBindingSource, "Студенти");
        }

        private void заявиНаВибірToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SwitchTable(selectionsBindingSource, "Заяви на вибір");
        }

        // Функція збереження внесених змін у базі даних
        private bool SaveAllData()
        {
            try
            {
                this.Validate();
                this.disciplinesBindingSource.EndEdit();
                this.studentsBindingSource.EndEdit();
                this.selectionsBindingSource.EndEdit();

                // Оновлюємо дані у базі через менеджер адаптерів
                this.tableAdapterManager.UpdateAll(this.studentCabinetDBDataSet);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти зміни: " + ex.Message,
                    "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Збереження по кліку на іконку дискети в панелі навігації
        private void disciplinesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            if (SaveAllData())
            {
                MessageBox.Show("Дані успішно оновлено в базі!", "Збереження",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Відкриття форми деталей (зв'язок 1:M)
        private void деталіВиборуДисциплінToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DetailsForm df = new DetailsForm();
                df.ShowDialog();

                // Оновлюємо дані в усіх трьох таблицях після закриття форми деталей
                this.disciplinesTableAdapter.Fill(this.studentCabinetDBDataSet.Disciplines);
                this.studentsTableAdapter.Fill(this.studentCabinetDBDataSet.Students);
                this.selectionsTableAdapter.Fill(this.studentCabinetDBDataSet.Selections);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося відкрити детальний огляд: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void редакторЗапитівToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QueryEdit qe = new QueryEdit();
            qe.Show();
        }

        // Додати нового студента
        private void додатиСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (EditForm dlg = new EditForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    studentsTableAdapter.InsertQuery(
                        dlg.SNP,
                        dlg.GroupName,
                        dlg.CourseYear,
                        dlg.Email
                    );

                    studentsTableAdapter.Fill(studentCabinetDBDataSet.Students);
                    studentCabinetDBDataSet.AcceptChanges();
                }
            }
        }

        // Змінити виділеного студента
        private void змінитиСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (disciplinesDataGridView.CurrentRow == null || disciplinesDataGridView.CurrentRow.IsNewRow)
                return;

            var rowView = disciplinesDataGridView.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (rowView == null)
                return;

            var row = (StudentCabinetDBDataSet.StudentsRow)rowView.Row;

            int oldId = row.student_id;
            string oldSnp = row.SNP;
            string oldGroup = row.group_name;
            int oldCourse = row.course_year;
            string oldEmail = row.email;

            using (EditForm dlg = new EditForm(oldSnp, oldGroup, oldCourse, oldEmail))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    studentsTableAdapter.UpdateQuery(
                        dlg.SNP,
                        dlg.GroupName,
                        dlg.CourseYear,
                        dlg.Email,
                        oldId,
                        oldSnp,
                        oldGroup,
                        oldCourse,
                        oldEmail,
                        oldId
                    );

                    studentsTableAdapter.Fill(studentCabinetDBDataSet.Students);
                    studentCabinetDBDataSet.AcceptChanges();
                }
            }
        }

        // Видалити виділеного студента
        private void видалитиСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (disciplinesDataGridView.CurrentRow == null || disciplinesDataGridView.CurrentRow.IsNewRow)
                return;

            var rowView = disciplinesDataGridView.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (rowView == null)
                return;

            var row = (StudentCabinetDBDataSet.StudentsRow)rowView.Row;

            var confirm = MessageBox.Show(
                $"Видалити запис студента «{row.SNP}»?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                studentsTableAdapter.DeleteQuery(
                    row.student_id,
                    row.SNP,
                    row.group_name,
                    row.course_year,
                    row.email
                );

                studentsTableAdapter.Fill(studentCabinetDBDataSet.Students);
                studentCabinetDBDataSet.AcceptChanges();
            }
        }
    }
}