namespace StudentCabinetApp
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.studentCabinetDBDataSet = new StudentCabinetApp.StudentCabinetDBDataSet();
            this.disciplinesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.disciplinesTableAdapter = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.DisciplinesTableAdapter();
            this.tableAdapterManager = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.TableAdapterManager();
            this.selectionsTableAdapter = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.SelectionsTableAdapter();
            this.studentsTableAdapter = new StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.StudentsTableAdapter();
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
            this.disciplinesDataGridView = new System.Windows.Forms.DataGridView();
            this.studentidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sNPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseyearDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.selectionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.таблиціToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.дисципліниToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.студентиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.заявиНаВибірToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оглядToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.деталіВиборуДисциплінToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.редакторЗапитівToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.змінитиСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.додатиСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.видалитиСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.searchButton = new System.Windows.Forms.Button();
            this.applyFilterButton = new System.Windows.Forms.Button();
            this.clearFilterButton = new System.Windows.Forms.Button();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.studentCabinetDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingNavigator)).BeginInit();
            this.disciplinesBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsBindingSource)).BeginInit();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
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
            this.tableAdapterManager.StudentsTableAdapter = this.studentsTableAdapter;
            this.tableAdapterManager.UpdateOrder = StudentCabinetApp.StudentCabinetDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // selectionsTableAdapter
            // 
            this.selectionsTableAdapter.ClearBeforeFill = true;
            // 
            // studentsTableAdapter
            // 
            this.studentsTableAdapter.ClearBeforeFill = true;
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
            this.disciplinesBindingNavigator.Location = new System.Drawing.Point(15, 52);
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
            // disciplinesDataGridView
            // 
            this.disciplinesDataGridView.AutoGenerateColumns = false;
            this.disciplinesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.disciplinesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.disciplinesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.studentidDataGridViewTextBoxColumn,
            this.sNPDataGridViewTextBoxColumn,
            this.groupnameDataGridViewTextBoxColumn,
            this.courseyearDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn});
            this.disciplinesDataGridView.DataSource = this.studentsBindingSource;
            this.disciplinesDataGridView.Location = new System.Drawing.Point(12, 214);
            this.disciplinesDataGridView.Name = "disciplinesDataGridView";
            this.disciplinesDataGridView.RowHeadersWidth = 51;
            this.disciplinesDataGridView.RowTemplate.Height = 24;
            this.disciplinesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.disciplinesDataGridView.Size = new System.Drawing.Size(928, 251);
            this.disciplinesDataGridView.TabIndex = 1;
            // 
            // studentidDataGridViewTextBoxColumn
            // 
            this.studentidDataGridViewTextBoxColumn.DataPropertyName = "student_id";
            this.studentidDataGridViewTextBoxColumn.HeaderText = "student_id";
            this.studentidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.studentidDataGridViewTextBoxColumn.Name = "studentidDataGridViewTextBoxColumn";
            this.studentidDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sNPDataGridViewTextBoxColumn
            // 
            this.sNPDataGridViewTextBoxColumn.DataPropertyName = "SNP";
            this.sNPDataGridViewTextBoxColumn.HeaderText = "SNP";
            this.sNPDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sNPDataGridViewTextBoxColumn.Name = "sNPDataGridViewTextBoxColumn";
            // 
            // groupnameDataGridViewTextBoxColumn
            // 
            this.groupnameDataGridViewTextBoxColumn.DataPropertyName = "group_name";
            this.groupnameDataGridViewTextBoxColumn.HeaderText = "group_name";
            this.groupnameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.groupnameDataGridViewTextBoxColumn.Name = "groupnameDataGridViewTextBoxColumn";
            // 
            // courseyearDataGridViewTextBoxColumn
            // 
            this.courseyearDataGridViewTextBoxColumn.DataPropertyName = "course_year";
            this.courseyearDataGridViewTextBoxColumn.HeaderText = "course_year";
            this.courseyearDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.courseyearDataGridViewTextBoxColumn.Name = "courseyearDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "email";
            this.emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // studentsBindingSource
            // 
            this.studentsBindingSource.DataMember = "Students";
            this.studentsBindingSource.DataSource = this.studentCabinetDBDataSet;
            // 
            // selectionsBindingSource
            // 
            this.selectionsBindingSource.DataMember = "Selections";
            this.selectionsBindingSource.DataSource = this.studentCabinetDBDataSet;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(952, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.таблиціToolStripMenuItem,
            this.оглядToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(952, 28);
            this.menuStrip2.TabIndex = 3;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // таблиціToolStripMenuItem
            // 
            this.таблиціToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.дисципліниToolStripMenuItem,
            this.студентиToolStripMenuItem,
            this.заявиНаВибірToolStripMenuItem});
            this.таблиціToolStripMenuItem.Name = "таблиціToolStripMenuItem";
            this.таблиціToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.таблиціToolStripMenuItem.Text = "Таблиці:";
            // 
            // дисципліниToolStripMenuItem
            // 
            this.дисципліниToolStripMenuItem.Name = "дисципліниToolStripMenuItem";
            this.дисципліниToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.дисципліниToolStripMenuItem.Text = "Дисципліни";
            this.дисципліниToolStripMenuItem.Click += new System.EventHandler(this.дисципліниToolStripMenuItem_Click_1);
            // 
            // студентиToolStripMenuItem
            // 
            this.студентиToolStripMenuItem.Name = "студентиToolStripMenuItem";
            this.студентиToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.студентиToolStripMenuItem.Text = "Студенти";
            this.студентиToolStripMenuItem.Click += new System.EventHandler(this.студентиToolStripMenuItem_Click_1);
            // 
            // заявиНаВибірToolStripMenuItem
            // 
            this.заявиНаВибірToolStripMenuItem.Name = "заявиНаВибірToolStripMenuItem";
            this.заявиНаВибірToolStripMenuItem.Size = new System.Drawing.Size(197, 26);
            this.заявиНаВибірToolStripMenuItem.Text = "Заяви на вибір";
            this.заявиНаВибірToolStripMenuItem.Click += new System.EventHandler(this.заявиНаВибірToolStripMenuItem_Click_1);
            // 
            // оглядToolStripMenuItem
            // 
            this.оглядToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.деталіВиборуДисциплінToolStripMenuItem,
            this.редакторЗапитівToolStripMenuItem,
            this.змінитиСтудентаToolStripMenuItem,
            this.додатиСтудентаToolStripMenuItem,
            this.видалитиСтудентаToolStripMenuItem});
            this.оглядToolStripMenuItem.Name = "оглядToolStripMenuItem";
            this.оглядToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.оглядToolStripMenuItem.Text = "Огляд:";
            // 
            // деталіВиборуДисциплінToolStripMenuItem
            // 
            this.деталіВиборуДисциплінToolStripMenuItem.Name = "деталіВиборуДисциплінToolStripMenuItem";
            this.деталіВиборуДисциплінToolStripMenuItem.Size = new System.Drawing.Size(267, 26);
            this.деталіВиборуДисциплінToolStripMenuItem.Text = "Деталі вибору дисциплін";
            this.деталіВиборуДисциплінToolStripMenuItem.Click += new System.EventHandler(this.деталіВиборуДисциплінToolStripMenuItem_Click);
            // 
            // редакторЗапитівToolStripMenuItem
            // 
            this.редакторЗапитівToolStripMenuItem.Name = "редакторЗапитівToolStripMenuItem";
            this.редакторЗапитівToolStripMenuItem.Size = new System.Drawing.Size(267, 26);
            this.редакторЗапитівToolStripMenuItem.Text = "Редактор запитів";
            this.редакторЗапитівToolStripMenuItem.Click += new System.EventHandler(this.редакторЗапитівToolStripMenuItem_Click);
            // 
            // змінитиСтудентаToolStripMenuItem
            // 
            this.змінитиСтудентаToolStripMenuItem.Name = "змінитиСтудентаToolStripMenuItem";
            this.змінитиСтудентаToolStripMenuItem.Size = new System.Drawing.Size(267, 26);
            this.змінитиСтудентаToolStripMenuItem.Text = "Змінити студента";
            this.змінитиСтудентаToolStripMenuItem.Click += new System.EventHandler(this.змінитиСтудентаToolStripMenuItem_Click);
            // 
            // додатиСтудентаToolStripMenuItem
            // 
            this.додатиСтудентаToolStripMenuItem.Name = "додатиСтудентаToolStripMenuItem";
            this.додатиСтудентаToolStripMenuItem.Size = new System.Drawing.Size(267, 26);
            this.додатиСтудентаToolStripMenuItem.Text = "Додати студента";
            this.додатиСтудентаToolStripMenuItem.Click += new System.EventHandler(this.додатиСтудентаToolStripMenuItem_Click);
            // 
            // видалитиСтудентаToolStripMenuItem
            // 
            this.видалитиСтудентаToolStripMenuItem.Name = "видалитиСтудентаToolStripMenuItem";
            this.видалитиСтудентаToolStripMenuItem.Size = new System.Drawing.Size(267, 26);
            this.видалитиСтудентаToolStripMenuItem.Text = "Видалити студента";
            this.видалитиСтудентаToolStripMenuItem.Click += new System.EventHandler(this.видалитиСтудентаToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Дисципліни";
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(391, 109);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(75, 23);
            this.searchButton.TabIndex = 5;
            this.searchButton.Text = "Пошук";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // applyFilterButton
            // 
            this.applyFilterButton.Location = new System.Drawing.Point(19, 153);
            this.applyFilterButton.Name = "applyFilterButton";
            this.applyFilterButton.Size = new System.Drawing.Size(154, 23);
            this.applyFilterButton.TabIndex = 6;
            this.applyFilterButton.Text = "Накласти фільтр";
            this.applyFilterButton.UseVisualStyleBackColor = true;
            this.applyFilterButton.Click += new System.EventHandler(this.applyFilterButton_Click);
            // 
            // clearFilterButton
            // 
            this.clearFilterButton.Location = new System.Drawing.Point(196, 153);
            this.clearFilterButton.Name = "clearFilterButton";
            this.clearFilterButton.Size = new System.Drawing.Size(150, 23);
            this.clearFilterButton.TabIndex = 7;
            this.clearFilterButton.Text = "Зняти фільтр";
            this.clearFilterButton.UseVisualStyleBackColor = true;
            this.clearFilterButton.Click += new System.EventHandler(this.clearFilterButton_Click);
            // 
            // searchTextBox
            // 
            this.searchTextBox.Location = new System.Drawing.Point(18, 109);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(328, 22);
            this.searchTextBox.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(952, 477);
            this.Controls.Add(this.searchTextBox);
            this.Controls.Add(this.clearFilterButton);
            this.Controls.Add(this.applyFilterButton);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.disciplinesDataGridView);
            this.Controls.Add(this.disciplinesBindingNavigator);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Вибір вибіркових дисциплін";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.studentCabinetDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesBindingNavigator)).EndInit();
            this.disciplinesBindingNavigator.ResumeLayout(false);
            this.disciplinesBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.disciplinesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectionsBindingSource)).EndInit();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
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
        private System.Windows.Forms.DataGridView disciplinesDataGridView;
        private StudentCabinetDBDataSetTableAdapters.StudentsTableAdapter studentsTableAdapter;
        private System.Windows.Forms.BindingSource studentsBindingSource;
        private StudentCabinetDBDataSetTableAdapters.SelectionsTableAdapter selectionsTableAdapter;
        private System.Windows.Forms.BindingSource selectionsBindingSource;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem таблиціToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem дисципліниToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem студентиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem заявиНаВибірToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оглядToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem деталіВиборуДисциплінToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem редакторЗапитівToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sNPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn courseyearDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.ToolStripMenuItem змінитиСтудентаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem додатиСтудентаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem видалитиСтудентаToolStripMenuItem;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Button applyFilterButton;
        private System.Windows.Forms.Button clearFilterButton;
        private System.Windows.Forms.TextBox searchTextBox;
    }
}

