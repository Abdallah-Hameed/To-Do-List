using System.Windows.Forms;

namespace SpaceToDoList
{
    public class MyMessageBox
    {
        public static void ShowErrorMessage(string Message)
        {
            MessageBox.Show(Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfoMessage(string Message,string Title = "Info")
        {
            MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        public static DialogResult DialogResult(string Message)
        {
            return MessageBox.Show(Message, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        }
    }
}