using System;
using System.Threading;
using System.Threading.Tasks;

namespace TruckSystem.Interfaces
{
    public interface ITruckExitProcessor
    {
        Task<RunResult> RunAsync(CancellationToken ct = default);
    }

    public sealed class RunResult
    {
        public bool Started { get; set; }
        public bool Completed { get; set; }
        public string Message { get; set; } = "";
        public Exception Error { get; set; }
    }
}