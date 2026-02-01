using Observer.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Observer.Subjects
{
    public class UISub : IObserver
    {
        Control control;
        public UISub(Control control)
        { 
            this.control = control;
        }
        public void Update(string data)
        {
            if (control != null)
                control.Text = data;
        }
    }
}
