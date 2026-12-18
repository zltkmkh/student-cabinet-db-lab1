using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentCabinetApp
{
    public class FilterDialogForm : Form
    {
        private readonly CheckedListBox _clbList;
        private readonly NumericUpDown _nudMin;
        private readonly NumericUpDown _nudMax;
        private readonly decimal _absMin;
        private readonly decimal _absMax;

        public List<string> SelectedValues { get; private set; } = new List<string>();
        public decimal MinValue { get; private set; }
        public decimal MaxValue { get; private set; }

        public FilterDialogForm(
            string title,
            string listLabel,
            IEnumerable<string> options,
            IEnumerable<string> preselected,
            string rangeLabel,
            decimal absMin,
            decimal absMax,
            decimal? currentMin,
            decimal? currentMax)
        {
            _absMin = absMin;
            _absMax = absMax;

            Text = title;
            Size = new Size(350, 350);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblList = new Label { Text = listLabel, Left = 15, Top = 14, AutoSize = true };
            _clbList = new CheckedListBox
            {
                Left = 15,
                Top = 36,
                Width = 305,
                Height = 140,
                CheckOnClick = true
            };

            var selectedSet = new HashSet<string>(preselected ?? Enumerable.Empty<string>());
            foreach (var opt in (options ?? Enumerable.Empty<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(x => x))
            {
                _clbList.Items.Add(opt, selectedSet.Contains(opt));
            }

            var lblRange = new Label { Text = rangeLabel, Left = 15, Top = 190, AutoSize = true };

            var lblMin = new Label { Text = "Від:", Left = 15, Top = 218, AutoSize = true };
            _nudMin = new NumericUpDown
            {
                Left = 50,
                Top = 214,
                Width = 95,
                Minimum = _absMin,
                Maximum = _absMax,
                Value = Clamp(currentMin ?? _absMin, _absMin, _absMax)
            };

            var lblMax = new Label { Text = "До:", Left = 165, Top = 218, AutoSize = true };
            _nudMax = new NumericUpDown
            {
                Left = 200,
                Top = 214,
                Width = 95,
                Minimum = _absMin,
                Maximum = _absMax,
                Value = Clamp(currentMax ?? _absMax, _absMin, _absMax)
            };

            var btnOk = new Button { Text = "ОК", Left = 145, Top = 265, Width = 80, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Скасувати", Left = 235, Top = 265, Width = 85, DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;

            Controls.AddRange(new Control[]
            {
                lblList, _clbList, lblRange, lblMin, _nudMin, lblMax, _nudMax, btnOk, btnCancel
            });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private static decimal Clamp(decimal val, decimal min, decimal max) =>
            val < min ? min : (val > max ? max : val);

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (_nudMin.Value > _nudMax.Value)
            {
                MessageBox.Show("Мінімальне значення не може бути більшим за максимальне.",
                    "Перевірка фільтра", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            SelectedValues = _clbList.CheckedItems.Cast<string>().ToList();
            MinValue = _nudMin.Value;
            MaxValue = _nudMax.Value;
        }
    }
}