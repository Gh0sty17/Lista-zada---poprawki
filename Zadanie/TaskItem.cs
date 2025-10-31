using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie
{
    [Serializable]
    public class TaskItem
    {
        public string Text { get; set; }
        public bool IsDone {  get; set; }
    }
}
