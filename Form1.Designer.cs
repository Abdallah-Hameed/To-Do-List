namespace SpaceToDoList
{
    partial class frmSpaceToDoList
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
            this.epValidate = new System.Windows.Forms.ErrorProvider(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.FileMenuStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.msSave = new System.Windows.Forms.ToolStripMenuItem();
            this.msLoad = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.msExit = new System.Windows.Forms.ToolStripMenuItem();
            this.EditToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.msClear = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.msTasks = new System.Windows.Forms.ToolStripMenuItem();
            this.msCalendar = new System.Windows.Forms.ToolStripMenuItem();
            this.msProgress = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.msAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.tmItIsTaskTime = new System.Windows.Forms.Timer(this.components);
            this.Tabs = new System.Windows.Forms.TabControl();
            this.tbpTasks = new System.Windows.Forms.TabPage();
            this.lblProgressBarIntbTasks = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearchByNumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchByName = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chklsbTasks = new System.Windows.Forms.CheckedListBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.gbAddTask = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNewTask = new System.Windows.Forms.TextBox();
            this.dtpTaskDateTime = new System.Windows.Forms.DateTimePicker();
            this.tbpCalendar = new System.Windows.Forms.TabPage();
            this.lblTasksInSelectedDate = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.label9 = new System.Windows.Forms.Label();
            this.lsbSelectedDayTasks = new System.Windows.Forms.ListBox();
            this.tbpProgress = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblTotalTasks = new System.Windows.Forms.Label();
            this.lblCompletedTasks = new System.Windows.Forms.Label();
            this.lblPendingTasks = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblProgressIntbProgress = new System.Windows.Forms.Label();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.epValidate)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.Tabs.SuspendLayout();
            this.tbpTasks.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbAddTask.SuspendLayout();
            this.tbpCalendar.SuspendLayout();
            this.tbpProgress.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // epValidate
            // 
            this.epValidate.ContainerControl = this;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.LightGray;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenuStrip,
            this.EditToolStripMenuItem,
            this.toolStripMenuItem8,
            this.toolStripMenuItem5});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(1364, 29);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // FileMenuStrip
            // 
            this.FileMenuStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msSave,
            this.msLoad,
            this.toolStripSeparator2,
            this.msExit});
            this.FileMenuStrip.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FileMenuStrip.Name = "FileMenuStrip";
            this.FileMenuStrip.Size = new System.Drawing.Size(50, 25);
            this.FileMenuStrip.Text = "File";
            // 
            // msSave
            // 
            this.msSave.BackColor = System.Drawing.Color.LightGray;
            this.msSave.Name = "msSave";
            this.msSave.Size = new System.Drawing.Size(118, 26);
            this.msSave.Text = "Save";
            this.msSave.Click += new System.EventHandler(this.msSave_Click);
            // 
            // msLoad
            // 
            this.msLoad.BackColor = System.Drawing.Color.LightGray;
            this.msLoad.Name = "msLoad";
            this.msLoad.Size = new System.Drawing.Size(118, 26);
            this.msLoad.Text = "Load";
            this.msLoad.Click += new System.EventHandler(this.msLoad_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.BackColor = System.Drawing.Color.Gray;
            this.toolStripSeparator2.ForeColor = System.Drawing.Color.DarkRed;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(115, 6);
            // 
            // msExit
            // 
            this.msExit.BackColor = System.Drawing.Color.LightGray;
            this.msExit.ForeColor = System.Drawing.Color.DarkRed;
            this.msExit.Name = "msExit";
            this.msExit.Size = new System.Drawing.Size(118, 26);
            this.msExit.Text = "Exit";
            this.msExit.Click += new System.EventHandler(this.msExit_Click);
            // 
            // EditToolStripMenuItem
            // 
            this.EditToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msEdit,
            this.msClear});
            this.EditToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditToolStripMenuItem.Name = "EditToolStripMenuItem";
            this.EditToolStripMenuItem.Size = new System.Drawing.Size(52, 25);
            this.EditToolStripMenuItem.Text = "Edit";
            // 
            // msEdit
            // 
            this.msEdit.BackColor = System.Drawing.Color.LightGray;
            this.msEdit.Enabled = false;
            this.msEdit.Name = "msEdit";
            this.msEdit.Size = new System.Drawing.Size(195, 26);
            this.msEdit.Text = "Edit Task";
            this.msEdit.Click += new System.EventHandler(this.msEdit_Click);
            // 
            // msClear
            // 
            this.msClear.BackColor = System.Drawing.Color.LightGray;
            this.msClear.Name = "msClear";
            this.msClear.Size = new System.Drawing.Size(195, 26);
            this.msClear.Text = "Clear All Tasks";
            this.msClear.Click += new System.EventHandler(this.msClear_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msTasks,
            this.msCalendar,
            this.msProgress});
            this.toolStripMenuItem8.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(60, 25);
            this.toolStripMenuItem8.Text = "View";
            // 
            // msTasks
            // 
            this.msTasks.BackColor = System.Drawing.Color.LightGray;
            this.msTasks.Name = "msTasks";
            this.msTasks.Size = new System.Drawing.Size(150, 26);
            this.msTasks.Text = "Tasks";
            this.msTasks.Click += new System.EventHandler(this.msTasks_Click);
            // 
            // msCalendar
            // 
            this.msCalendar.BackColor = System.Drawing.Color.LightGray;
            this.msCalendar.Name = "msCalendar";
            this.msCalendar.Size = new System.Drawing.Size(150, 26);
            this.msCalendar.Text = "Calendar";
            this.msCalendar.Click += new System.EventHandler(this.msCalendar_Click);
            // 
            // msProgress
            // 
            this.msProgress.BackColor = System.Drawing.Color.LightGray;
            this.msProgress.Name = "msProgress";
            this.msProgress.Size = new System.Drawing.Size(150, 26);
            this.msProgress.Text = "Progress";
            this.msProgress.Click += new System.EventHandler(this.msProgress_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msAbout});
            this.toolStripMenuItem5.Font = new System.Drawing.Font("Segoe UI Historic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(58, 25);
            this.toolStripMenuItem5.Text = "Help";
            // 
            // msAbout
            // 
            this.msAbout.BackColor = System.Drawing.Color.LightGray;
            this.msAbout.Name = "msAbout";
            this.msAbout.Size = new System.Drawing.Size(127, 26);
            this.msAbout.Text = "About";
            this.msAbout.Click += new System.EventHandler(this.msAbout_Click);
            // 
            // tmItIsTaskTime
            // 
            this.tmItIsTaskTime.Enabled = true;
            this.tmItIsTaskTime.Interval = 1000;
            this.tmItIsTaskTime.Tick += new System.EventHandler(this.tmItIsTaskTime_Tick);
            // 
            // Tabs
            // 
            this.Tabs.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.Tabs.Controls.Add(this.tbpTasks);
            this.Tabs.Controls.Add(this.tbpCalendar);
            this.Tabs.Controls.Add(this.tbpProgress);
            this.Tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Tabs.Location = new System.Drawing.Point(0, 29);
            this.Tabs.Name = "Tabs";
            this.Tabs.SelectedIndex = 0;
            this.Tabs.Size = new System.Drawing.Size(1364, 595);
            this.Tabs.TabIndex = 22;
            // 
            // tbpTasks
            // 
            this.tbpTasks.BackColor = System.Drawing.Color.DarkGray;
            this.tbpTasks.Controls.Add(this.lblProgressBarIntbTasks);
            this.tbpTasks.Controls.Add(this.label5);
            this.tbpTasks.Controls.Add(this.progressBar1);
            this.tbpTasks.Controls.Add(this.groupBox1);
            this.tbpTasks.Controls.Add(this.label4);
            this.tbpTasks.Controls.Add(this.label2);
            this.tbpTasks.Controls.Add(this.chklsbTasks);
            this.tbpTasks.Controls.Add(this.btnDelete);
            this.tbpTasks.Controls.Add(this.label3);
            this.tbpTasks.Controls.Add(this.gbAddTask);
            this.tbpTasks.Location = new System.Drawing.Point(4, 25);
            this.tbpTasks.Name = "tbpTasks";
            this.tbpTasks.Padding = new System.Windows.Forms.Padding(3);
            this.tbpTasks.Size = new System.Drawing.Size(1356, 566);
            this.tbpTasks.TabIndex = 0;
            this.tbpTasks.Text = "Tasks";
            // 
            // lblProgressBarIntbTasks
            // 
            this.lblProgressBarIntbTasks.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblProgressBarIntbTasks.AutoSize = true;
            this.lblProgressBarIntbTasks.BackColor = System.Drawing.Color.Transparent;
            this.lblProgressBarIntbTasks.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgressBarIntbTasks.Location = new System.Drawing.Point(660, 498);
            this.lblProgressBarIntbTasks.Name = "lblProgressBarIntbTasks";
            this.lblProgressBarIntbTasks.Size = new System.Drawing.Size(38, 19);
            this.lblProgressBarIntbTasks.TabIndex = 6;
            this.lblProgressBarIntbTasks.Text = "0%";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label5.Location = new System.Drawing.Point(559, 454);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(241, 32);
            this.label5.TabIndex = 55;
            this.label5.Text = "Control and progress";
            // 
            // progressBar1
            // 
            this.progressBar1.BackColor = System.Drawing.Color.Silver;
            this.progressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar1.ForeColor = System.Drawing.Color.Brown;
            this.progressBar1.Location = new System.Drawing.Point(3, 529);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1350, 34);
            this.progressBar1.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtSearchByNumber);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtSearchByName);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.ForeColor = System.Drawing.Color.Transparent;
            this.groupBox1.Location = new System.Drawing.Point(990, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(342, 190);
            this.groupBox1.TabIndex = 54;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(6, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 26);
            this.label1.TabIndex = 28;
            this.label1.Text = "By number:";
            // 
            // txtSearchByNumber
            // 
            this.txtSearchByNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchByNumber.BackColor = System.Drawing.Color.Silver;
            this.txtSearchByNumber.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchByNumber.Location = new System.Drawing.Point(126, 87);
            this.txtSearchByNumber.Name = "txtSearchByNumber";
            this.txtSearchByNumber.Size = new System.Drawing.Size(207, 33);
            this.txtSearchByNumber.TabIndex = 26;
            this.txtSearchByNumber.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtSearchByNumber_MouseClick);
            this.txtSearchByNumber.TextChanged += new System.EventHandler(this.txtSearchByNumber_TextChanged);
            this.txtSearchByNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearchByNumber_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label8.Location = new System.Drawing.Point(6, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 26);
            this.label8.TabIndex = 25;
            this.label8.Text = "By name:";
            // 
            // txtSearchByName
            // 
            this.txtSearchByName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchByName.BackColor = System.Drawing.Color.Silver;
            this.txtSearchByName.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchByName.Location = new System.Drawing.Point(126, 20);
            this.txtSearchByName.Name = "txtSearchByName";
            this.txtSearchByName.Size = new System.Drawing.Size(207, 33);
            this.txtSearchByName.TabIndex = 1;
            this.txtSearchByName.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtSearchByName_MouseClick);
            this.txtSearchByName.TextChanged += new System.EventHandler(this.txtSearchByName_TextChanged);
            this.txtSearchByName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(182, 142);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(95, 36);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Palatino Linotype", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label4.Location = new System.Drawing.Point(1042, 1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(239, 39);
            this.label4.TabIndex = 53;
            this.label4.Text = "Search for a task";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(610, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 39);
            this.label2.TabIndex = 51;
            this.label2.Text = "Tasks list";
            // 
            // chklsbTasks
            // 
            this.chklsbTasks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chklsbTasks.BackColor = System.Drawing.Color.Silver;
            this.chklsbTasks.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklsbTasks.FormattingEnabled = true;
            this.chklsbTasks.Items.AddRange(new object[] {
            " "});
            this.chklsbTasks.Location = new System.Drawing.Point(390, 43);
            this.chklsbTasks.Name = "chklsbTasks";
            this.chklsbTasks.Size = new System.Drawing.Size(578, 334);
            this.chklsbTasks.TabIndex = 48;
            this.chklsbTasks.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.chklsbTasks_ItemCheck);
            this.chklsbTasks.SelectedIndexChanged += new System.EventHandler(this.chklsbTasks_SelectedIndexChanged);
            this.chklsbTasks.KeyDown += new System.Windows.Forms.KeyEventHandler(this.chklsbTasks_KeyDown);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnDelete.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(634, 388);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 36);
            this.btnDelete.TabIndex = 49;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label3.Location = new System.Drawing.Point(121, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 39);
            this.label3.TabIndex = 33;
            this.label3.Text = "Add tasks";
            // 
            // gbAddTask
            // 
            this.gbAddTask.BackColor = System.Drawing.Color.Transparent;
            this.gbAddTask.Controls.Add(this.label7);
            this.gbAddTask.Controls.Add(this.btnAddTask);
            this.gbAddTask.Controls.Add(this.label6);
            this.gbAddTask.Controls.Add(this.txtNewTask);
            this.gbAddTask.Controls.Add(this.dtpTaskDateTime);
            this.gbAddTask.ForeColor = System.Drawing.Color.Transparent;
            this.gbAddTask.Location = new System.Drawing.Point(25, 42);
            this.gbAddTask.Name = "gbAddTask";
            this.gbAddTask.Size = new System.Drawing.Size(342, 190);
            this.gbAddTask.TabIndex = 37;
            this.gbAddTask.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label7.Location = new System.Drawing.Point(17, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 26);
            this.label7.TabIndex = 24;
            this.label7.Text = "Name:";
            // 
            // btnAddTask
            // 
            this.btnAddTask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddTask.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnAddTask.FlatAppearance.BorderSize = 0;
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTask.ForeColor = System.Drawing.Color.White;
            this.btnAddTask.Location = new System.Drawing.Point(94, 137);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(95, 36);
            this.btnAddTask.TabIndex = 3;
            this.btnAddTask.Text = "Add";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label6.Location = new System.Drawing.Point(17, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 26);
            this.label6.TabIndex = 23;
            this.label6.Text = "Date:";
            // 
            // txtNewTask
            // 
            this.txtNewTask.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewTask.BackColor = System.Drawing.Color.Silver;
            this.txtNewTask.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewTask.Location = new System.Drawing.Point(94, 21);
            this.txtNewTask.Name = "txtNewTask";
            this.txtNewTask.Size = new System.Drawing.Size(207, 33);
            this.txtNewTask.TabIndex = 0;
            this.txtNewTask.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNewTask_KeyDown);
            // 
            // dtpTaskDateTime
            // 
            this.dtpTaskDateTime.CustomFormat = "mm:HH - yyyy/MM/dd";
            this.dtpTaskDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTaskDateTime.Location = new System.Drawing.Point(94, 87);
            this.dtpTaskDateTime.Name = "dtpTaskDateTime";
            this.dtpTaskDateTime.ShowUpDown = true;
            this.dtpTaskDateTime.Size = new System.Drawing.Size(117, 20);
            this.dtpTaskDateTime.TabIndex = 22;
            // 
            // tbpCalendar
            // 
            this.tbpCalendar.BackColor = System.Drawing.Color.DarkGray;
            this.tbpCalendar.Controls.Add(this.lblTasksInSelectedDate);
            this.tbpCalendar.Controls.Add(this.monthCalendar1);
            this.tbpCalendar.Controls.Add(this.label9);
            this.tbpCalendar.Controls.Add(this.lsbSelectedDayTasks);
            this.tbpCalendar.Location = new System.Drawing.Point(4, 25);
            this.tbpCalendar.Name = "tbpCalendar";
            this.tbpCalendar.Padding = new System.Windows.Forms.Padding(3);
            this.tbpCalendar.Size = new System.Drawing.Size(1356, 566);
            this.tbpCalendar.TabIndex = 1;
            this.tbpCalendar.Text = "Calendar";
            // 
            // lblTasksInSelectedDate
            // 
            this.lblTasksInSelectedDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTasksInSelectedDate.AutoSize = true;
            this.lblTasksInSelectedDate.BackColor = System.Drawing.Color.Transparent;
            this.lblTasksInSelectedDate.Font = new System.Drawing.Font("Palatino Linotype", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasksInSelectedDate.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTasksInSelectedDate.Location = new System.Drawing.Point(865, 10);
            this.lblTasksInSelectedDate.Name = "lblTasksInSelectedDate";
            this.lblTasksInSelectedDate.Size = new System.Drawing.Size(147, 39);
            this.lblTasksInSelectedDate.TabIndex = 39;
            this.lblTasksInSelectedDate.Text = "Tasks List";
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.BackColor = System.Drawing.Color.Silver;
            this.monthCalendar1.Location = new System.Drawing.Point(85, 212);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 0;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label9.Location = new System.Drawing.Point(33, 171);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(308, 32);
            this.label9.TabIndex = 34;
            this.label9.Text = "Choose date to show tasks:";
            // 
            // lsbSelectedDayTasks
            // 
            this.lsbSelectedDayTasks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsbSelectedDayTasks.BackColor = System.Drawing.Color.Silver;
            this.lsbSelectedDayTasks.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsbSelectedDayTasks.ForeColor = System.Drawing.Color.Black;
            this.lsbSelectedDayTasks.FormattingEnabled = true;
            this.lsbSelectedDayTasks.ItemHeight = 19;
            this.lsbSelectedDayTasks.Location = new System.Drawing.Point(627, 52);
            this.lsbSelectedDayTasks.Name = "lsbSelectedDayTasks";
            this.lsbSelectedDayTasks.Size = new System.Drawing.Size(623, 479);
            this.lsbSelectedDayTasks.TabIndex = 1;
            // 
            // tbpProgress
            // 
            this.tbpProgress.BackColor = System.Drawing.Color.DarkGray;
            this.tbpProgress.Controls.Add(this.label14);
            this.tbpProgress.Controls.Add(this.groupBox4);
            this.tbpProgress.Controls.Add(this.label11);
            this.tbpProgress.Controls.Add(this.lblProgressIntbProgress);
            this.tbpProgress.Controls.Add(this.progressBar2);
            this.tbpProgress.Location = new System.Drawing.Point(4, 25);
            this.tbpProgress.Name = "tbpProgress";
            this.tbpProgress.Padding = new System.Windows.Forms.Padding(3);
            this.tbpProgress.Size = new System.Drawing.Size(1356, 566);
            this.tbpProgress.TabIndex = 2;
            this.tbpProgress.Text = "Progress";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label14.Location = new System.Drawing.Point(600, 207);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(164, 39);
            this.label14.TabIndex = 60;
            this.label14.Text = "Statistics";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox4.BackColor = System.Drawing.Color.Transparent;
            this.groupBox4.Controls.Add(this.lblTotalTasks);
            this.groupBox4.Controls.Add(this.lblCompletedTasks);
            this.groupBox4.Controls.Add(this.lblPendingTasks);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.ForeColor = System.Drawing.Color.Transparent;
            this.groupBox4.Location = new System.Drawing.Point(485, 243);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(395, 263);
            this.groupBox4.TabIndex = 59;
            this.groupBox4.TabStop = false;
            // 
            // lblTotalTasks
            // 
            this.lblTotalTasks.AutoSize = true;
            this.lblTotalTasks.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTasks.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTasks.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTotalTasks.Location = new System.Drawing.Point(320, 28);
            this.lblTotalTasks.Name = "lblTotalTasks";
            this.lblTotalTasks.Size = new System.Drawing.Size(37, 39);
            this.lblTotalTasks.TabIndex = 61;
            this.lblTotalTasks.Text = "0";
            // 
            // lblCompletedTasks
            // 
            this.lblCompletedTasks.AutoSize = true;
            this.lblCompletedTasks.BackColor = System.Drawing.Color.Transparent;
            this.lblCompletedTasks.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedTasks.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblCompletedTasks.Location = new System.Drawing.Point(320, 114);
            this.lblCompletedTasks.Name = "lblCompletedTasks";
            this.lblCompletedTasks.Size = new System.Drawing.Size(37, 39);
            this.lblCompletedTasks.TabIndex = 62;
            this.lblCompletedTasks.Text = "0";
            // 
            // lblPendingTasks
            // 
            this.lblPendingTasks.AutoSize = true;
            this.lblPendingTasks.BackColor = System.Drawing.Color.Transparent;
            this.lblPendingTasks.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingTasks.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblPendingTasks.Location = new System.Drawing.Point(320, 192);
            this.lblPendingTasks.Name = "lblPendingTasks";
            this.lblPendingTasks.Size = new System.Drawing.Size(37, 39);
            this.lblPendingTasks.TabIndex = 63;
            this.lblPendingTasks.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label13.Location = new System.Drawing.Point(6, 28);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(203, 39);
            this.label13.TabIndex = 61;
            this.label13.Text = "Total tasks:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label12.Location = new System.Drawing.Point(6, 114);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(294, 39);
            this.label12.TabIndex = 60;
            this.label12.Text = "Completed tasks:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label10.Location = new System.Drawing.Point(6, 192);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(251, 39);
            this.label10.TabIndex = 59;
            this.label10.Text = "Pending tasks:";
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Green;
            this.label11.Location = new System.Drawing.Point(558, 44);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(171, 33);
            this.label11.TabIndex = 58;
            this.label11.Text = "Completed:";
            // 
            // lblProgressIntbProgress
            // 
            this.lblProgressIntbProgress.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblProgressIntbProgress.AutoSize = true;
            this.lblProgressIntbProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgressIntbProgress.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgressIntbProgress.ForeColor = System.Drawing.Color.Green;
            this.lblProgressIntbProgress.Location = new System.Drawing.Point(724, 45);
            this.lblProgressIntbProgress.Name = "lblProgressIntbProgress";
            this.lblProgressIntbProgress.Size = new System.Drawing.Size(64, 33);
            this.lblProgressIntbProgress.TabIndex = 57;
            this.lblProgressIntbProgress.Text = "0%";
            // 
            // progressBar2
            // 
            this.progressBar2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar2.BackColor = System.Drawing.Color.Silver;
            this.progressBar2.ForeColor = System.Drawing.Color.Brown;
            this.progressBar2.Location = new System.Drawing.Point(7, 90);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(1350, 34);
            this.progressBar2.TabIndex = 56;
            // 
            // frmSpaceToDoList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1364, 624);
            this.Controls.Add(this.Tabs);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmSpaceToDoList";
            this.Text = "Space To Do List";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.epValidate)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.Tabs.ResumeLayout(false);
            this.tbpTasks.ResumeLayout(false);
            this.tbpTasks.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbAddTask.ResumeLayout(false);
            this.gbAddTask.PerformLayout();
            this.tbpCalendar.ResumeLayout(false);
            this.tbpCalendar.PerformLayout();
            this.tbpProgress.ResumeLayout(false);
            this.tbpProgress.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.GroupBox gbAddTask;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.CheckedListBox chklsbTasks;
        public System.Windows.Forms.Button btnDelete;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.ProgressBar progressBar1;
        public System.Windows.Forms.TabControl Tabs;
        public System.Windows.Forms.TabPage tbpTasks;
        public System.Windows.Forms.Button btnAddTask;
        public System.Windows.Forms.TextBox txtNewTask;
        public System.Windows.Forms.DateTimePicker dtpTaskDateTime;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox txtSearchByName;
        public System.Windows.Forms.Button btnSearch;
        public System.Windows.Forms.Label lblProgressBarIntbTasks;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtSearchByNumber;
        public System.Windows.Forms.ErrorProvider epValidate;
        public System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.Timer tmItIsTaskTime;
        public System.Windows.Forms.TabPage tbpCalendar;
        public System.Windows.Forms.ListBox lsbSelectedDayTasks;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label lblTasksInSelectedDate;
        private System.Windows.Forms.ToolStripMenuItem FileMenuStrip;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private System.Windows.Forms.ToolStripMenuItem msTasks;
        private System.Windows.Forms.ToolStripMenuItem msCalendar;
        private System.Windows.Forms.ToolStripMenuItem msProgress;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem msAbout;
        public System.Windows.Forms.ToolStripMenuItem EditToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem msEdit;
        public System.Windows.Forms.ToolStripMenuItem msClear;
        public System.Windows.Forms.ToolStripMenuItem msSave;
        public System.Windows.Forms.ToolStripMenuItem msLoad;
        public System.Windows.Forms.ToolStripMenuItem msExit;
        public System.Windows.Forms.Label label11;
        public System.Windows.Forms.Label lblProgressIntbProgress;
        public System.Windows.Forms.ProgressBar progressBar2;
        public System.Windows.Forms.GroupBox groupBox4;
        public System.Windows.Forms.Label label13;
        public System.Windows.Forms.Label label12;
        public System.Windows.Forms.Label label10;
        public System.Windows.Forms.Label label14;
        public System.Windows.Forms.Label lblTotalTasks;
        public System.Windows.Forms.Label lblCompletedTasks;
        public System.Windows.Forms.Label lblPendingTasks;
        public System.Windows.Forms.TabPage tbpProgress;
        public System.Windows.Forms.MonthCalendar monthCalendar1;
    }
}

