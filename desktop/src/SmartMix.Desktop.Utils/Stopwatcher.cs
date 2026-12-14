using System;
using System.Diagnostics;

namespace BSU.Utils
{
    /// <summary>
    /// Класс для замеров задержек
    /// </summary>
    /// <example>
    /// <code>
    /// using (Stopwatcher stopwatcher = new Stopwatcher(nameof(MethodName), (mes) => Debug.WriteLine(mes))) // старт замера
    /// {
    /// 
    ///     ElapsedRestart(); // Промежуточный замер
    /// 
    /// } // стоп замера
    /// </code>
    /// </example>
    public class Stopwatcher : IDisposable
    {
        private readonly Stopwatch _stopwatch;
        private readonly Action<string> _log;
        private readonly string _methodName;

        private int _countElapsed;
        private int _countElapsedRestart;

        public Stopwatcher(string methodName, Action<string> log = null)
        {
            _methodName = methodName;
            _log = log;
            _stopwatch = new Stopwatch();
            _stopwatch.Start();
            _log?.Invoke($"{_methodName} анализ...");
        }

        public void Elapsed()
        {
            _countElapsed++;
            _log?.Invoke($"[{_countElapsed}]{_methodName} прошло время {_stopwatch.Elapsed}");
        }

        public void ElapsedRestart()
        {
            _countElapsedRestart++;
            _log?.Invoke($"[{_countElapsedRestart}]{_methodName} прошло время {_stopwatch.Elapsed}");
            _stopwatch.Restart();
        }

        public void Dispose()
        {
            _log?.Invoke($"[Dispose]{_methodName} прошло время {_stopwatch.Elapsed}");
            _stopwatch.Stop();
        }
    }
}
