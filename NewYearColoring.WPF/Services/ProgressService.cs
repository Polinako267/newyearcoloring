using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.Services
{
    public class ProgressService
    {
        public event Action<bool>? VisibilityChanged;

        public void Show() => VisibilityChanged?.Invoke(true);
        public void Hide() => VisibilityChanged?.Invoke(false);

        public async Task RunAsync(Func<Task> action)
        {
            Show();
            try { await action(); }
            finally { Hide(); }
        }
    }
}
