using System;
using System.IO;
using System.Windows.Media;

namespace NewYearColoring.Infrastructure.Audio
{
    public class MusicPlayerService
    {
        private readonly MediaPlayer _player = new();
        private bool _enabled = true;

        public void Play(string file)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "assets", "sounds", file);
            if (!File.Exists(path)) return;

            _player.Stop();
            _player.Open(new Uri(path));
            _player.MediaEnded += (_, _) =>
            {
                _player.Position = TimeSpan.Zero;
                if (_enabled) _player.Play();
            };

            if (_enabled) _player.Play();
        }

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled;
            if (enabled) _player.Play();
            else _player.Pause();
        }

        public void SetVolume(int volume) => _player.Volume = volume / 100.0;

        public void Stop() => _player.Stop();
    }
}
