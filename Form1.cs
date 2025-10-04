using System;
using System.Windows.Forms;

namespace SpaceToDoList
{
    public partial class frmSpaceToDoList : Form
    {
        public frmSpaceToDoList()
        {
            InitializeComponent();
        }

        MyTaskManager task;

        private void chklsbTasks_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((Action)(task.UpdateProgressBar));

            task.UpdateProgressBar();

            task.UpdateNumberOfCompletedTasks(e);

            task.UpdateNumberOfPendingTasks(e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            task = new MyTaskManager(this);

            tmItIsTaskTime.Interval = 1000;

            chklsbTasks.Items.Clear();

            progressBar1.Value = 0;

            txtNewTask.Focus();

            dtpTaskDateTime.Format = DateTimePickerFormat.Custom;

            dtpTaskDateTime.CustomFormat = "yyyy/MM/dd HH:mm";
        }

        private void chklsbTasks_KeyDown(object sender, KeyEventArgs e)
        {
            if (chklsbTasks.SelectedItems.Count == 1 && e.KeyCode == Keys.E)
            {
                msEdit_Click(sender, e);
            }

            if (chklsbTasks.SelectedItems.Count == 1 && e.KeyCode == Keys.Delete)
            {
                btnDelete_Click(sender, e);
            }

            if (chklsbTasks.SelectedItems.Count == 1 && e.KeyCode == Keys.Enter)
            {
                chklsbTasks.SetItemChecked(chklsbTasks.SelectedIndex, true);
            }
        }

        private void txtNewTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAddTask_Click(sender, e);

                e.SuppressKeyPress = true;
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);

                e.SuppressKeyPress = true;
            }
        }

        private void chklsbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chklsbTasks.SelectedIndex != -1)
            {
                msEdit.Enabled = true;
            }

            else
            {
                msEdit.Enabled = false;
            }
        }

        private void txtSearchByNumber_TextChanged(object sender, EventArgs e)
        {
            txtSearchByName.Text = string.Empty;
        }

        private void txtSearchByName_TextChanged(object sender, EventArgs e)
        {
            txtSearchByNumber.Text = string.Empty;
        }

        private void txtSearchByName_MouseClick(object sender, MouseEventArgs e)
        {
            txtSearchByNumber.Clear();
        }

        private void txtSearchByNumber_MouseClick(object sender, MouseEventArgs e)
        {
            txtSearchByName.Clear();
        }

        private void txtSearchByNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            task.Exit();
        }

        private void tmItIsTaskTime_Tick(object sender, EventArgs e)
        {
            task.SendNotificationToRemaind();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            task.SelectDateFromMonthCalendar();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            task.Add();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            task.Delete();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            task.Search();
        }

        private void btnShowTasksInSelectedDate_Click(object sender, EventArgs e)
        {
            task.SelectDateFromMonthCalendar();
        }

        private void msSave_Click(object sender, EventArgs e)
        {
            task.Save();
        }

        private void msLoad_Click(object sender, EventArgs e)
        {
            task.Load();
        }

        private void msExit_Click(object sender, EventArgs e)
        {
            task.Exit();
        }

        private void msEdit_Click(object sender, EventArgs e)
        {
            task.Edit();
        }

        private void msClear_Click(object sender, EventArgs e)
        {
            task.ClearAllTasks();
        }

        private void msTasks_Click(object sender, EventArgs e)
        {
            Tabs.SelectedTab = tbpTasks;
        }

        private void msCalendar_Click(object sender, EventArgs e)
        {
            Tabs.SelectedTab = tbpCalendar;
        }

        private void msProgress_Click(object sender, EventArgs e)
        {
            Tabs.SelectedTab = tbpProgress;
        }

        private void msAbout_Click(object sender, EventArgs e)
        {
            task.About();
        }
    }
}