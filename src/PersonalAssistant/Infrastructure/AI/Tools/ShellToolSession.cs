using Microsoft.Agents.AI.Tools.Shell;
using Microsoft.Extensions.AI;

namespace PersonalAssistant.Infrastructure.AI.Tools;

public sealed class ShellToolSession : IAsyncDisposable
{
    private readonly LocalShellExecutor _shellExecutor;
    public string Workspace { get; }

    public ShellToolSession(string workingDirectory)
    {
        Workspace = Path.GetFullPath(workingDirectory);

        Directory.CreateDirectory(Workspace);

        _shellExecutor = new LocalShellExecutor(
            new LocalShellExecutorOptions
            {
                WorkingDirectory = workingDirectory,
                Timeout = LocalShellExecutor.DefaultTimeout
            });
    }

    public AIFunction Tool => _shellExecutor.AsAIFunction(requireApproval: true);

    public ShellEnvironmentProvider EnvironmentProvider => new(_shellExecutor);

    public ValueTask DisposeAsync()
    {
        throw new NotImplementedException();
    }
}