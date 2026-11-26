using System.Diagnostics;

namespace MiniReports.Tests;

/// <summary>
/// Proves that .NET 11 Runtime Async is switched on (Directory.Build.props).
/// With compiler-generated async, a live stack trace after an await only shows
/// state-machine frames like <c>&lt;Level3&gt;d__3.MoveNext</c>. With Runtime Async,
/// the real methods appear on the stack.
/// Try it (a full rebuild is needed, the compiler flag is not tracked incrementally):
/// <c>dotnet build --no-incremental -p:UseRuntimeAsync=false</c>, then
/// <c>dotnet test --no-build -p:UseRuntimeAsync=false</c> and this test goes red.
/// </summary>
public class RuntimeAsyncTests
{
    [Fact]
    public async Task Live_stack_trace_shows_real_async_methods_not_state_machines()
    {
        var frames = await Level1();

        var ourMethods = frames
            .Select(f => f.GetMethod())
            .Where(m => m?.DeclaringType?.Assembly == typeof(RuntimeAsyncTests).Assembly)
            .Select(m => m!.Name)
            .ToList();

        Assert.Contains(nameof(Level3), ourMethods);
        Assert.DoesNotContain("MoveNext", ourMethods);
    }

    private static async Task<StackFrame[]> Level1()
    {
        await Task.Yield();
        return await Level2();
    }

    private static async Task<StackFrame[]> Level2()
    {
        await Task.Yield();
        return await Level3();
    }

    private static async Task<StackFrame[]> Level3()
    {
        await Task.Yield();
        return new StackTrace().GetFrames();
    }
}
