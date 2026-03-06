using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7._2_OOAP
{
    public class MagazineTask
    {
        public string Description { get; set; }
        public TaskType Type { get; set; }

        public MagazineTask(string description, TaskType type)
        {
            Description = description;
            Type = type;
        }
    }
}
