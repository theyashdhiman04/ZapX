using System;
using System.Threading;

namespace ZapX.Worker
{
    class Logger
    {
        static internal void WriteLine(string message)
        {
            Console.WriteLine($"{DateTime.UtcNow} | {Environment.MachineName} | {Thread.CurrentThread.ManagedThreadId} | {message}");
        }
    }
}