using System.Diagnostics;

namespace Lab6_WinForms
{
    public class GameTimer
    {
        private readonly Stopwatch _stopwatch;

        public GameTimer()
        {
            _stopwatch = new Stopwatch();
        }

        public void Start()
        {
            _stopwatch.Restart();
        }

        public void Stop()
        {
            _stopwatch.Stop();
        }

        public string GetElapsedTime()
        {
            return _stopwatch.Elapsed.ToString(@"mm\:ss");
        }
    }
}
