using System;
using System.IO;
using System.Windows.Media;

namespace NewYearColoring.Infrastructure.Audio
{
    public class SoundPlayerService
    {
        private readonly MediaPlayer _player = new();
        private bool _enabled = true;

        public void SetEnabled(bool enabled) => _enabled = enabled;

        public void Play(string soundFile)
        {
            if (!_enabled) return;
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "assets", "sounds", soundFile);
                if (!File.Exists(path)) return;

                _player.Stop();
                _player.Open(new Uri(path));
                _player.Play();
            }
            catch { }
        }
    }
}
