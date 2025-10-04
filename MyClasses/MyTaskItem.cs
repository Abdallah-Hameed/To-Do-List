using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceToDoList
{
    internal class MyTaskItem
    {
        public string TaskTitle { get; set; }

        public DateTime TaskDate { get; set; }

        public int TaskNumber { get; set; }

        public override string ToString()
        {
            return $"{TaskNumber}: {TaskTitle} , {TaskDate: yyyy/MM/dd HH:mm}";
        }
    }
}
