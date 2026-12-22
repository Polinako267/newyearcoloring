using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Works
{
    public class DraftAutoSaveService
    {
        private readonly System.Timers.Timer _timer;

        public event Action? Tick;

        public DraftAutoSaveService()
        {
            _timer = new System.Timers.Timer(30_000);                         
            _timer.Elapsed += (_, _) => Tick?.Invoke();
            _timer.AutoReset = true;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
    }
}
