using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7._2_OOAP
{
    public abstract class Employee
    {
        protected Employee _nextEmployee;

        public string PositionName { get; protected set; }
        public void SetNext(Employee next)
        {
            _nextEmployee = next;
        }

        public virtual void HandleTask(MagazineTask task, ListBox log)
        {
            if (_nextEmployee != null)
            {
                log.Items.Add($"{this.PositionName} передає задачу далі...");
                _nextEmployee.HandleTask(task, log);
            }
        }
    }
}
