// The Chaldea licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace VpnTester;

internal class Utils
{
    public static Task<string> ExecuteCommandAsync(string command, CancellationToken cancellationToken = default)
    {
        return ExecuteCommandAsync("/bin/bash", $"-c \"{command}\"", cancellationToken);
    }

    public static async Task<string> ExecuteCommandAsync(string fileName, string command, CancellationToken cancellationToken)
    {
        var processInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = command,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process();
        process.StartInfo = processInfo;
        process.Start();

        var error = await process.StandardError.ReadToEndAsync(cancellationToken);
        var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);

        await WaitForExitAsync(process, cancellationToken);
        if (process.ExitCode != 0)
            throw new ExternalException(error, process.ExitCode);

        return output;
    }

    private static async Task WaitForExitAsync(Process process, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<bool>();

        // Attach event to complete task when process exits
        process.Exited += (_, _) => tcs.TrySetResult(true);
        process.EnableRaisingEvents = true;

        // Wait for process exit or cancellation
        await tcs.Task.WaitAsync(cancellationToken);
    }
}
