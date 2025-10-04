using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Resources;
using System.Windows.Forms;

namespace SpaceToDoList
{
    public class MyTaskManager
    {
        private frmSpaceToDoList _Form;

        public MyTaskManager(frmSpaceToDoList form)
        {
            _Form = form;
        }    

        public void UpdateProgressBar()
        {
            int Total = _Form.chklsbTasks.Items.Count;

            if (Total == 0)
            {
               _Form.progressBar1.Value = 0;

                _Form.lblProgressBarIntbTasks.Text = "0%";

                _Form.progressBar2.Value = 0;

                _Form.lblProgressIntbProgress.Text = "0%";

                return;
            }

            int Done = _Form.chklsbTasks.CheckedItems.Count;

            int Percent = (Done * 100) / Total;

            _Form.progressBar1.Value = Percent;

            _Form.lblProgressBarIntbTasks.Text = $"{Percent}%";

            _Form.progressBar2.Value = Percent;

            _Form.lblProgressIntbProgress.Text = $"{Percent}%";
        }

        public void UpdateTotalNumberOfTasks()
        {
            int TotalTasks = _Form.chklsbTasks.Items.Count;

            _Form.lblTotalTasks.Text = TotalTasks.ToString();
        }

        public void UpdateNumberOfCompletedTasks(ItemCheckEventArgs e =null)
        {
            int CompletedTasks = _Form.chklsbTasks.CheckedItems.Count;

            if (e != null)
            {
                if (e.NewValue == CheckState.Checked)
                {
                    CompletedTasks++;
                }

                else if (e.NewValue == CheckState.Unchecked)
                {
                    CompletedTasks--;
                }
            }

            _Form.lblCompletedTasks.Text = CompletedTasks.ToString();
        }

        public void UpdateNumberOfPendingTasks(ItemCheckEventArgs e = null)
        {
            int PendingTasks = _Form.chklsbTasks.Items.Count - _Form.chklsbTasks.CheckedItems.Count;

            if (e != null)
            {
                if (e.NewValue == CheckState.Checked)
                {
                    PendingTasks--;
                }

                else if (e.NewValue == CheckState.Unchecked)
                {
                    PendingTasks++;
                }
            }

            _Form.lblPendingTasks.Text = PendingTasks.ToString();
        }

        public void Update()
        {
            UpdateProgressBar();

            UpdateTotalNumberOfTasks();

            UpdateNumberOfCompletedTasks();

            UpdateNumberOfPendingTasks();
        }

        public void Save()
        {
            if (_Form.chklsbTasks.Items.Count == 0)
            {
                MyMessageBox.ShowErrorMessage("Tasks list is empty!");

                return;
            }

            else
            {
                SaveFileDialog saveFile = new SaveFileDialog();

                saveFile.InitialDirectory = @"E:\Study\Programming\Programming With Abo Hadhood\Phase 2\C# Projects\SpaceToDoList";

                saveFile.Filter = "text files|*.txt";

                saveFile.FileName = "My Tasks";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(saveFile.FileName))
                    {
                        for (int i = 0; i < _Form.chklsbTasks.Items.Count; i++)
                        {
                            if (_Form.chklsbTasks.Items[i] is MyTaskItem task)
                            {
                                bool isChecked = _Form.chklsbTasks.GetItemChecked(i);

                                string Line = (isChecked ? "\u2705" : "\u274C") + $"{task.TaskNumber} | {task.TaskTitle} | {task.TaskDate:yyyy/MM/dd HH:mm}";

                                sw.WriteLine(Line);
                            }
                        }
                    }

                    MyMessageBox.ShowInfoMessage("Saved successfully!");
                }
            }

            Update();
        }

        public void Load()
        {
            OpenFileDialog openfile = new OpenFileDialog();

            openfile.InitialDirectory = @"E:\Study\Programming\Programming With Abo Hadhood\Phase 2\C# Projects\SpaceToDoList";

            openfile.Filter = "text files|*.txt";

            openfile.FileName = "My Tasks";

            if (openfile.ShowDialog() == DialogResult.OK)
            {
                _Form.chklsbTasks.Items.Clear();

                using (StreamReader sr = new StreamReader(openfile.FileName))
                {
                    string Line;

                    while ((Line = sr.ReadLine()) != null)
                    {
                        bool isChecked = Line.StartsWith("\u2705");

                        string taskData = Line.Substring(1).Trim();

                        string[] parts = taskData.Split('|');

                        if(parts.Length==3)
                        {
                            if (int.TryParse(parts[0], out int Number) && DateTime.TryParse(parts[2], out DateTime date))
                            {
                                MyTaskItem task = new MyTaskItem
                                {
                                    TaskNumber = Number,

                                    TaskTitle = parts[1].Trim(),

                                    TaskDate = date
                                };

                                _Form.chklsbTasks.Items.Add(task, isChecked);

                            }
                        }
                    }
                }

                Update();

                MyMessageBox.ShowInfoMessage("Loaded successfully");
            }
        }

        public void Add()
        {
            if (!MyValidator.ValidateTextBoxWhiteSpace(_Form.txtNewTask, _Form.epValidate, "Task should have a value"))
                return;

            MyTaskItem NewTask = new MyTaskItem
            {
                TaskNumber = _Form.chklsbTasks.Items.Count + 1,

                TaskTitle = _Form.txtNewTask.Text.Trim(),

                TaskDate = _Form.dtpTaskDateTime.Value
            };

            if (NewTask.TaskDate <= DateTime.Now)
            {
                MyMessageBox.ShowErrorMessage("Invalid date");

                return;
            }

            else
            {
                _Form.chklsbTasks.Items.Add(NewTask);

                _Form.txtNewTask.Clear();

                Update();
            }

            Update();

            _Form.txtNewTask.Focus();
        }

        public void Delete()
        {
            if (_Form.chklsbTasks.SelectedIndex >= 0)
            {
                _Form.chklsbTasks.Items.RemoveAt(_Form.chklsbTasks.SelectedIndex);

                Update();

                return;
            }

            if (_Form.chklsbTasks.SelectedItems.Count == 0)
            {
                MyMessageBox.ShowErrorMessage("Please select a task to delete");

                return;
            }

            Update();
        }

        public void Exit()
        {
            DialogResult ExitResult = MyMessageBox.DialogResult("Are you sure you want to exit ?");

            if (ExitResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        public void ClearAllTasks()
        {
            if (_Form.chklsbTasks.Items.Count == 0)
            {
                MyMessageBox.ShowErrorMessage("There are no tasks in the list");

                return;
            }

            DialogResult ClearAllResults = MyMessageBox.DialogResult("Are you sure you want to delete all tasks ?");

            if (ClearAllResults == DialogResult.Yes)
            {
                _Form.chklsbTasks.Items.Clear();

                _Form.msEdit.Enabled = false;

                Update();
            }

            Update();
        }

        public void SearchByName()
        {
            if (string.IsNullOrWhiteSpace(_Form.txtSearchByName.Text))
            {
                MyMessageBox.ShowErrorMessage("Please enter a task to search for!");

                return;
            }

            string TaskName = _Form.txtSearchByName.Text.Trim().ToLower();

            for (int i = 0; i < _Form.chklsbTasks.Items.Count; i++)
            {
                MyTaskItem Task = (MyTaskItem)_Form.chklsbTasks.Items[i];

                if (Task.TaskTitle.ToLower().Trim() == TaskName)
                {
                    MyMessageBox.ShowInfoMessage($"The task is found! Rank : {Task.TaskNumber}");

                    return;
                }
            }

            MyMessageBox.ShowErrorMessage("Task is not found!");
        }

        public void SearchByNumber()
        {
            if (string.IsNullOrWhiteSpace(_Form.txtSearchByNumber.Text))
            {
                MyMessageBox.ShowErrorMessage("Please enter a task to search for!");

                return;
            }

            string NumberString = _Form.txtSearchByNumber.Text.Trim();

            int TaskNumber = int.Parse(NumberString);

            for (int i = 0; i < _Form.chklsbTasks.Items.Count; i++)
            {
                MyTaskItem Task = (MyTaskItem)_Form.chklsbTasks.Items[i];

                if (Task.TaskNumber == TaskNumber)
                {
                    MyMessageBox.ShowInfoMessage($"The task is found! Name : {Task.TaskTitle}");

                    return;
                }
            }

            MyMessageBox.ShowErrorMessage("Task is not found!");
        }

        public void Search()
        {
            if (_Form.txtSearchByName.Text == string.Empty)
            {
                SearchByNumber();
            }

            else
            {
                SearchByName();
            }
        }

        public void Edit()
        {
            int index = _Form.chklsbTasks.SelectedIndex;

            MyTaskItem task = (MyTaskItem)_Form.chklsbTasks.Items[index];

            string currentName = task.TaskTitle;

            string input = Interaction.InputBox("Please enter the new name for the task", "Edit task name", currentName);

            if (string.IsNullOrWhiteSpace(input))
                return;

            task.TaskTitle = input.Trim();

            _Form.chklsbTasks.Items[index] = task;
        }

        public void SendNotificationToRemaind()
        {
            DateTime now = DateTime.Now;

            foreach (MyTaskItem task in _Form.chklsbTasks.Items)
            {
                if (now.ToString("yyyy/MM/dd HH:mm") == task.TaskDate.ToString("yyyy/MM/dd HH:mm"))
                {
                    _Form.tmItIsTaskTime.Interval = 60000;

                    MyNotifyIcons.InformationNotifyIcon("Task Reminder", task.TaskTitle, 10000);
                }
            }
        }

        public void ShowTasksForDate(DateTime SelectedDate)
        {
            _Form.lsbSelectedDayTasks.Items.Clear();

            short TasksCounter = 0;

            string Task = string.Empty;

            foreach (MyTaskItem t in _Form.chklsbTasks.Items)
            {
                if (t.TaskDate.Date == SelectedDate.Date)
                {
                    TasksCounter++;

                    Task = TasksCounter.ToString() + "_" + t;

                    _Form.lsbSelectedDayTasks.Items.Add(Task);
                }
            }

            if (_Form.lsbSelectedDayTasks.Items.Count == 0)
            {
                _Form.lsbSelectedDayTasks.Items.Add("No tasks for this date.");
            }
        }

        public void SelectDateFromMonthCalendar()
        {
            DateTime selectedDate = _Form.monthCalendar1.SelectionStart.Date;

            ShowTasksForDate(selectedDate);

            _Form.lblTasksInSelectedDate.Text = "Tasks in " + selectedDate.ToShortDateString() + ":";
        }

        public void About()
        {
            MyMessageBox.ShowInfoMessage("\uD83D\uDCCCSpace To-Do List\nVersion: 1.0\nDeveloped By [Abdallah Hameed]\n\u00A9 2025 All Rights Reserved", "About");
        }
    }
}
