namespace StudentCabinetApp
{
    partial class DetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label discipline_idLabel;
            System.Windows.Forms.Label titleLabel;
            System.Windows.Forms.Label teacherLabel;
            System.Windows.Forms.Label creditsLabel;
            System.Windows.Forms.Label max_seatsLabel;
            System.Windows.Forms.Label departmentLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetailsForm));
            this.studentCabinetDBDataSet = new StudentCabinetApp.StudentCabinetDBDataSet();
            this.disciplinesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.disciplinesTableAdapter = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.DisciplinesTableAdapter();
            this.tableAdapterManager = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.TableAdapterManager();
            this.selectionsTableAdapter = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.SelectionsTableAdapter();
            this.disciplinesBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.disciplinesBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.discipline_idTextBox = new System.Windows.Forms.TextBox();
            this.titleTextBox = new System.Windows.Forms.TextBox();
            this.teacherTextBox = new System.Windows.Forms.TextBox();
            this.creditsTextBox = new System.Windows.Forms.TextBox();
            this.max_seatsTextBox = new System.Windows.Forms.TextBox();
            this.departmentTextBox = new System.Windows.Forms.TextBox();
            this.selectionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.selectionsDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            discipline_idLabel = new System.Windows.Forms.Label();
            titleLabel = new System.Windows.Forms.Label();
            teacherLabel = new System.Windows.Forms.Label();
            creditsLabel = new System.Windows.Forms.Label();
            max_seatsLabel = new System.Windows.Forms.Label();
            departmentLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.studentCabinetDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingNavigator)).BeginInit();
            this.disciplinesBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // discipline_idLabel
            // 
            discipline_idLabel.AutoSize = true;
            discipline_idLabel.Location = new System.Drawing.Point(27, 44);
            discipline_idLabel.Name = "discipline_idLabel";
            discipline_idLabel.Size = new System.Drawing.Size(81, 16);
            discipline_idLabel.TabIndex = 1;
            discipline_idLabel.Text = "discipline id:";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new System.Drawing.Point(27, 69);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new System.Drawing.Size(30, 16);
            titleLabel.TabIndex = 3;
            titleLabel.Text = "title:";
            // 
            // teacherLabel
            // 
            teacherLabel.AutoSize = true;
            teacherLabel.Location = new System.Drawing.Point(27, 97);
            teacherLabel.Name = "teacherLabel";
            teacherLabel.Size = new System.Drawing.Size(55, 16);
            teacherLabel.TabIndex = 5;
            teacherLabel.Text = "teacher:";
            // 
            // creditsLabel
            // 
            creditsLabel.AutoSize = true;
            creditsLabel.Location = new System.Drawing.Point(27, 125);
            creditsLabel.Name = "creditsLabel";
            creditsLabel.Size = new System.Drawing.Size(50, 16);
            creditsLabel.TabIndex = 7;
            creditsLabel.Text = "credits:";
            // 
            // max_seatsLabel
            // 
            max_seatsLabel.AutoSize = true;
            max_seatsLabel.Location = new System.Drawing.Point(27, 153);
            max_seatsLabel.Name = "max_seatsLabel";
            max_seatsLabel.Size = new System.Drawing.Size(71, 16);
            max_seatsLabel.TabIndex = 9;
            max_seatsLabel.Text = "max seats:";
            // 
            // departmentLabel
            // 
            departmentLabel.AutoSize = true;
            departmentLabel.Location = new System.Drawing.Point(27, 181);
            departmentLabel.Name = "departmentLabel";
            departmentLabel.Size = new System.Drawing.Size(78, 16);
            departmentLabel.TabIndex = 11;
            departmentLabel.Text = "department:";
            // 
            // studentCabinetDBDataSet
            // 
            this.studentCabinetDBDataSet.DataSetName = "StudentCabinetDBDataSet";
            this.studentCabinetDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // disciplinesBindingSource
            // 
            this.disciplinesBindingSource.DataMember = "Disciplines";
            this.disciplinesBindingSource.DataSource = this.studentCabinetDBDataSet;
            // 
            // disciplinesTableAdapter
            // 
            this.disciplinesTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DisciplinesTableAdapter = this.disciplinesTableAdapter;
            this.tableAdapterManager.SelectionsTableAdapter = this.selectionsTableAdapter;
            this.tableAdapterManager.StudentsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // selectionsTableAdapter
            // 
            this.selectionsTableAdapter.ClearBeforeFill = true;
            // 
            // disciplinesBindingNavigator
            // 
            this.disciplinesBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.disciplinesBindingNavigator.BindingSource = this.disciplinesBindingSource;
            this.disciplinesBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.disciplinesBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.disciplinesBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.disciplinesBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.disciplinesBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.disciplinesBindingNavigatorSaveItem});
            this.disciplinesBindingNavigator.Location = new System.Drawing.Point(20, 4);
            this.disciplinesBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.disciplinesBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.disciplinesBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.disciplinesBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.disciplinesBindingNavigator.Name = "disciplinesBindingNavigator";
            this.disciplinesBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.disciplinesBindingNavigator.Size = new System.Drawing.Size(331, 27);
            this.disciplinesBindingNavigator.TabIndex = 0;
            this.disciplinesBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(45, 24);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // disciplinesBindingNavigatorSaveItem
            // 
            this.disciplinesBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.disciplinesBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("disciplinesBindingNavigatorSaveItem.Image")));
            this.disciplinesBindingNavigatorSaveItem.Name = "disciplinesBindingNavigatorSaveItem";
            this.disciplinesBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.disciplinesBindingNavigatorSaveItem.Text = "Save Data";
            this.disciplinesBindingNavigatorSaveItem.Click += new System.EventHandler(this.disciplinesBindingNavigatorSaveItem_Click);
            // 
            // discipline_idTextBox
            // 
            this.discipline_idTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "discipline_id", true));
            this.discipline_idTextBox.Location = new System.Drawing.Point(114, 38);
            this.discipline_idTextBox.Name = "discipline_idTextBox";
            this.discipline_idTextBox.ReadOnly = true;
            this.discipline_idTextBox.Size = new System.Drawing.Size(100, 22);
            this.discipline_idTextBox.TabIndex = 2;
            // 
            // titleTextBox
            // 
            this.titleTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "title", true));
            this.titleTextBox.Location = new System.Drawing.Point(114, 66);
            this.titleTextBox.Name = "titleTextBox";
            this.titleTextBox.Size = new System.Drawing.Size(100, 22);
            this.titleTextBox.TabIndex = 4;
            // 
            // teacherTextBox
            // 
            this.teacherTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "teacher", true));
            this.teacherTextBox.Location = new System.Drawing.Point(114, 94);
            this.teacherTextBox.Name = "teacherTextBox";
            this.teacherTextBox.Size = new System.Drawing.Size(100, 22);
            this.teacherTextBox.TabIndex = 6;
            // 
            // creditsTextBox
            // 
            this.creditsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "credits", true));
            this.creditsTextBox.Location = new System.Drawing.Point(114, 122);
            this.creditsTextBox.Name = "creditsTextBox";
            this.creditsTextBox.Size = new System.Drawing.Size(100, 22);
            this.creditsTextBox.TabIndex = 8;
            // 
            // max_seatsTextBox
            // 
            this.max_seatsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "max_seats", true));
            this.max_seatsTextBox.Location = new System.Drawing.Point(114, 150);
            this.max_seatsTextBox.Name = "max_seatsTextBox";
            this.max_seatsTextBox.Size = new System.Drawing.Size(100, 22);
            this.max_seatsTextBox.TabIndex = 10;
            // 
            // departmentTextBox
            // 
            this.departmentTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.disciplinesBindingSource, "department", true));
            this.departmentTextBox.Location = new System.Drawing.Point(114, 178);
            this.departmentTextBox.Name = "departmentTextBox";
            this.departmentTextBox.Size = new System.Drawing.Size(100, 22);
            this.departmentTextBox.TabIndex = 12;
            // 
            // selectionsBindingSource
            // 
            this.selectionsBindingSource.DataMember = "FK_Selections_Disciplines";
            this.selectionsBindingSource.DataSource = this.disciplinesBindingSource;
            // 
            // selectionsDataGridView
            // 
            this.selectionsDataGridView.AutoGenerateColumns = false;
            this.selectionsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.selectionsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.selectionsDataGridView.DataSource = this.selectionsBindingSource;
            this.selectionsDataGridView.Location = new System.Drawing.Point(12, 221);
            this.selectionsDataGridView.Name = "selectionsDataGridView";
            this.selectionsDataGridView.RowHeadersWidth = 51;
            this.selectionsDataGridView.RowTemplate.Height = 24;
            this.selectionsDataGridView.Size = new System.Drawing.Size(752, 220);
            this.selectionsDataGridView.TabIndex = 13;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "selection_id";
            this.dataGridViewTextBoxColumn1.HeaderText = "selection_id";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "student_id";
            this.dataGridViewTextBoxColumn2.HeaderText = "student_id";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "discipline_id";
            this.dataGridViewTextBoxColumn3.HeaderText = "discipline_id";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "selection_date";
            this.dataGridViewTextBoxColumn4.HeaderText = "selection_date";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "priority";
            this.dataGridViewTextBoxColumn5.HeaderText = "priority";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "status";
            this.dataGridViewTextBoxColumn6.HeaderText = "status";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(20, 496);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 23);
            this.button1.TabIndex = 14;
            this.button1.Text = "Підтвердити зміни";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // DetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 531);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.selectionsDataGridView);
            this.Controls.Add(discipline_idLabel);
            this.Controls.Add(this.discipline_idTextBox);
            this.Controls.Add(titleLabel);
            this.Controls.Add(this.titleTextBox);
            this.Controls.Add(teacherLabel);
            this.Controls.Add(this.teacherTextBox);
            this.Controls.Add(creditsLabel);
            this.Controls.Add(this.creditsTextBox);
            this.Controls.Add(max_seatsLabel);
            this.Controls.Add(this.max_seatsTextBox);
            this.Controls.Add(departmentLabel);
            this.Controls.Add(this.departmentTextBox);
            this.Controls.Add(this.disciplinesBindingNavigator);
            this.Name = "DetailsForm";
            this.Text = "DetailsForm";
            this.Load += new System.EventHandler(this.DetailsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.studentCabinetDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingNavigator)).EndInit();
            this.disciplinesBindingNavigator.ResumeLayout(false);
            this.disciplinesBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private StudentCabinetDBDataSet studentCabinetDBDataSet;
        private System.Windows.Forms.BindingSource disciplinesBindingSource;
        private StudentCabinetDBDataSetTableAdapters.DisciplinesTableAdapter disciplinesTableAdapter;
        private StudentCabinetDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator disciplinesBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton disciplinesBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox discipline_idTextBox;
        private System.Windows.Forms.TextBox titleTextBox;
        private System.Windows.Forms.TextBox teacherTextBox;
        private System.Windows.Forms.TextBox creditsTextBox;
        private System.Windows.Forms.TextBox max_seatsTextBox;
        private System.Windows.Forms.TextBox departmentTextBox;
        private StudentCabinetDBDataSetTableAdapters.SelectionsTableAdapter selectionsTableAdapter;
        private System.Windows.Forms.BindingSource selectionsBindingSource;
        private System.Windows.Forms.DataGridView selectionsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.Button button1;
    }
}