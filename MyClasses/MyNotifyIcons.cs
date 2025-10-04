using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpaceToDoList
{
    public class MyNotifyIcons
    {
        public static void ErrorNotifyIcon(string niIconTitle, string niIconText, int Duration)
        {
            NotifyIcon ni = new NotifyIcon();

            ni.Visible = true;

            ni.Icon = SystemIcons.Error;

            ni.BalloonTipIcon = ToolTipIcon.Error;

            ni.BalloonTipTitle = niIconTitle;

            ni.BalloonTipText = niIconText;

            ni.ShowBalloonTip(Duration);
        }

        public static void InformationNotifyIcon(string niIconTitle, string niIconText,int Duration)
        {
            NotifyIcon ni = new NotifyIcon();

            ni.Visible = true;

            ni.Icon = SystemIcons.Information;

            ni.BalloonTipIcon = ToolTipIcon.Info;

            ni.BalloonTipTitle = niIconTitle;

            ni.BalloonTipText = niIconText;

            ni.ShowBalloonTip(Duration);
        }
    }
}
