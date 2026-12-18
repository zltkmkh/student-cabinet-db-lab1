using System;
using System.Data;
using System.Drawing;
using System.Linq;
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

                // За замовчуванням відкриваємо першу таблицю — Дисципліни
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
            // Скидаємо прив'язку та очищаємо старі стовпці від попередніх даних
            disciplinesDataGridView.DataSource = null;
            disciplinesDataGridView.Columns.Clear();
            disciplinesDataGridView.AutoGenerateColumns = true;

            // Прив'язуємо обране джерело даних і навігатор
            disciplinesDataGridView.DataSource = bs;
            disciplinesBindingNavigator.BindingSource = bs;
            label1.Text = title;
            _currentTableTitle = title;

            // Задаємо заголовки колонок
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
        }        // Обробники пунктів меню для перемикання між даними таблицями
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

        // Збереження по кліку на кнопку в панелі навігації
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
            if (label1.Text != "Студенти")
            {
                MessageBox.Show("Спочатку перемкніться на таблицю «Студенти».",
                    "Видалення студента", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (disciplinesDataGridView.CurrentRow == null || disciplinesDataGridView.CurrentRow.IsNewRow)
                return;

            var rowView = disciplinesDataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (!(rowView?.Row is StudentCabinetDBDataSet.StudentsRow row))
                return;

            var confirm = MessageBox.Show(
                $"Видалити запис студента «{row.SNP}»?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                row.Delete();
                studentsTableAdapter.Update(studentCabinetDBDataSet.Students);
                studentCabinetDBDataSet.AcceptChanges();
            }
        }
        private string _currentTableTitle = "Дисципліни";
        private DisciplinesFilterState _disciplinesFilter = new DisciplinesFilterState();
        private StudentsFilterState _studentsFilter = new StudentsFilterState();

        private void ClearSearchHighlight()
        {
            foreach (DataGridViewRow row in disciplinesDataGridView.Rows)
            {
                if (!row.IsNewRow)
                    row.DefaultCellStyle.BackColor = Color.Empty;
            }
            disciplinesDataGridView.Refresh();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string query = searchTextBox.Text.Trim();
            ClearSearchHighlight();

            if (string.IsNullOrEmpty(query))
                return;

            string currentTitle = string.IsNullOrEmpty(_currentTableTitle) ? label1.Text : _currentTableTitle;
            string[] targetFields = currentTitle == "Дисципліни"
                ? new[] { "title", "teacher" }
                : currentTitle == "Студенти"
                    ? new[] { "SNP", "group_name" }
                    : new[] { "status" };

            var targetColumns = disciplinesDataGridView.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible && targetFields.Any(f =>
                    (!string.IsNullOrEmpty(c.DataPropertyName) &&
                     c.DataPropertyName.Equals(f, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Name) &&
                     c.Name.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0)))
                .ToList();

            if (targetColumns.Count == 0)
            {
                targetColumns = disciplinesDataGridView.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .ToList();
            }

            bool scrolled = false;
            int matchesCount = 0;

            foreach (DataGridViewRow row in disciplinesDataGridView.Rows)
            {
                if (row.IsNewRow) continue;

                bool matched = targetColumns.Any(col =>
                {
                    string val = row.Cells[col.Index].Value?.ToString();
                    return !string.IsNullOrEmpty(val) &&
                           val.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
                });

                if (matched)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    matchesCount++;
                    if (!scrolled)
                    {
                        disciplinesDataGridView.FirstDisplayedScrollingRowIndex = row.Index;
                        scrolled = true;
                    }
                }
            }

            disciplinesDataGridView.Refresh();

            if (matchesCount == 0)
            {
                MessageBox.Show("Збігів не знайдено.", "Пошук",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Знайдено збігів: {matchesCount}.", "Пошук",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private static void GetNumericBounds(DataTable table, string columnName,
    decimal fallbackMin, decimal fallbackMax, out decimal minVal, out decimal maxVal)
        {
            var values = table.AsEnumerable()
                .Where(r => r[columnName] != DBNull.Value)
                .Select(r => Convert.ToDecimal(r[columnName]))
                .ToList();

            if (values.Count == 0)
            {
                minVal = fallbackMin;
                maxVal = fallbackMax;
                return;
            }

            minVal = values.Min();
            maxVal = values.Max();
            if (minVal == maxVal)
            {
                minVal = Math.Max(0, minVal - 1);
                maxVal = maxVal + 1;
            }
        }

        private void applyFilterButton_Click(object sender, EventArgs e)
        {
            var currentSource = disciplinesDataGridView.DataSource as BindingSource
                                ?? disciplinesBindingNavigator.BindingSource;

            if (currentSource == disciplinesBindingSource)
            {
                var table = studentCabinetDBDataSet.Disciplines;
                var departments = table.AsEnumerable()
                    .Select(r => r.Field<string>("department"))
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct();

                GetNumericBounds(table, "credits", 1, 10, out decimal minVal, out decimal maxVal);

                using (var dlg = new FilterDialogForm(
                    "Фільтр дисциплін",
                    "Кафедри:",
                    departments,
                    _disciplinesFilter.IsApplied ? _disciplinesFilter.Departments : null,
                    "Кредити (ECTS):",
                    minVal,
                    maxVal,
                    _disciplinesFilter.IsApplied ? _disciplinesFilter.MinCredits : (decimal?)null,
                    _disciplinesFilter.IsApplied ? _disciplinesFilter.MaxCredits : (decimal?)null))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        _disciplinesFilter = new DisciplinesFilterState
                        {
                            Departments = dlg.SelectedValues,
                            MinCredits = dlg.MinValue == minVal ? (int?)null : (int)dlg.MinValue,
                            MaxCredits = dlg.MaxValue == maxVal ? (int?)null : (int)dlg.MaxValue,
                            IsApplied = true
                        };
                        disciplinesBindingSource.Filter = _disciplinesFilter.ToRowFilter();
                        ClearSearchHighlight();
                    }
                }
            }
            else if (currentSource == studentsBindingSource)
            {
                var table = studentCabinetDBDataSet.Students;
                var groups = table.AsEnumerable()
                    .Select(r => r.Field<string>("group_name"))
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct();

                GetNumericBounds(table, "course_year", 1, 6, out decimal minCourse, out decimal maxCourse);

                using (var dlg = new FilterDialogForm(
                    "Фільтр студентів",
                    "Групи:",
                    groups,
                    _studentsFilter.IsApplied ? _studentsFilter.Groups : null,
                    "Курс:",
                    minCourse,
                    maxCourse,
                    _studentsFilter.IsApplied ? _studentsFilter.MinCourse : (decimal?)null,
                    _studentsFilter.IsApplied ? _studentsFilter.MaxCourse : (decimal?)null))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        _studentsFilter = new StudentsFilterState
                        {
                            Groups = dlg.SelectedValues,
                            MinCourse = dlg.MinValue == minCourse ? (int?)null : (int)dlg.MinValue,
                            MaxCourse = dlg.MaxValue == maxCourse ? (int?)null : (int)dlg.MaxValue,
                            IsApplied = true
                        };
                        studentsBindingSource.Filter = _studentsFilter.ToRowFilter();
                        ClearSearchHighlight();
                    }
                }
            }
        }

        private void clearFilterButton_Click(object sender, EventArgs e)
        {
            var currentSource = disciplinesDataGridView.DataSource as BindingSource
                                ?? disciplinesBindingNavigator.BindingSource;

            if (currentSource == disciplinesBindingSource)
            {
                _disciplinesFilter = new DisciplinesFilterState();
                disciplinesBindingSource.RemoveFilter();
            }
            else if (currentSource == studentsBindingSource)
            {
                _studentsFilter = new StudentsFilterState();
                studentsBindingSource.RemoveFilter();
            }

            ClearSearchHighlight();
        }
    }
}