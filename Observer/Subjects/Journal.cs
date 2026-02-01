using Observer.Observer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer.Subjects
{
    public class Journal : IObserver
    {
        private Observer.Observer obs;
        private string[] status = { "Waiting...", "Recived: ", "Working...", "Added new grade!" };
        private string chanel;
        public Journal(Observer.Observer obs, string chanel)
        {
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
