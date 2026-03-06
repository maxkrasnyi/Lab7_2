using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7._2_OOAP
{
    public class Editor : Employee
    {
        public Editor()
        {
            this.PositionName = "Редактор";
        }

        public override void HandleTask(MagazineTask task, ListBox log)
        {
            if (task.Type == TaskType.Editing)
            {
                log.Items.Add($"{this.PositionName} взяв задачу '{task.Description}'.");
            }
            else
            {
                base.HandleTask(task, log);
            }
        }
    }
}
