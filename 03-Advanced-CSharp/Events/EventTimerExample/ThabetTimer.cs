using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventTimerExample
{
    //declare two delegates for two events
    public delegate void TickRemain(int remaining);
    public delegate void TickEnd();
   
    public class ThabetTimer
    {
        public event TickRemain TickEvent;
        public event TickEnd TickEnd;

        int _Seconds;
        public ThabetTimer(int seconds)
        {
            _Seconds = seconds;
        }

        public void Start()
        {
            for (int i = _Seconds; i >0; i--)
            {
                //TickEvent
                OnTickEvent(i);
                //Thread.sleep
                Thread.Sleep(1000);
            }
            //TickEnded
            OnTickfinished();
        }

        public void OnTickEvent(int remaining)
        {
            TickEvent?.Invoke(remaining);
        }

        public void OnTickfinished()
        {
            TickEnd?.Invoke();
        }
    }

}
