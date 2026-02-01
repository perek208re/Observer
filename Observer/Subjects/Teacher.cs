using Observer.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Observer.Subjects
{
    public class Teacher : IObserver
    {
        private string name;
        private Observer.Observer obs;
        private string[] status = {"Chilling...", "Recived: ", "Working...", "Plan updated!"};
        private string chanel;
        public Teacher(string name, string chanel , Observer.Observer obs)
        {
            this.name = name;
            this.obs = obs;
            this.chanel = chanel;
            this.obs.Notify(this.chanel, status[0]);
        }
        public async void Update(string data)
        {
            obs.Notify(chanel, status[1] + data);

            await Task.Delay(2000);

            obs.Notify(chanel, status[2]);

            await Task.Delay(2000);

            obs.Notify(chanel, status[3]);

            await Task.Delay(2000);

            obs.Notify(chanel, status[0]);

        }
    }
}
