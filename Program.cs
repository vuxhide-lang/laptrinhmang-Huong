using System.Net;
using System.Net.Sockets;
using System.Text;
using BasicMath.Core.Abstractions;
using BasicMath.Core.DependencyInjection;
using BasicMath.Core.Enums;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddBasicMath();
var provider = services.BuildServiceProvider();
var mathService = provider.GetRequiredService<IBasicMathService>();

if (args.Length == 0)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run --project BasicMath.NetworkHost.csproj -- server");
    Console.WriteLine("  dotnet run --project BasicMath.NetworkHost.csproj -- client \"2 + 3\"");
    return;
}

var mode = args[0].ToLowerInvariant();
if (mode == "server")
{
    await RunServerAsync(mathService);
    return;
}

if (mode == "client")
{
    var payload = args.Length > 1 ? args[1] : "2 + 3";
    await RunClientAsync(payload);
    return;
}

Console.WriteLine($"Unsupported mode '{args[0]}'");

static async Task RunServerAsync(IBasicMathService mathService)
{
    var listener = new TcpListener(IPAddress.Loopback, 5001);
    listener.Start();
    Console.WriteLine("Math server listening on 127.0.0.1:5001");

    using var client = await listener.AcceptTcpClientAsync();
    using var stream = client.GetStream();
    using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
    using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

    var request = await reader.ReadLineAsync();
    Console.WriteLine($"Received: {request}");

    var response = EvaluateRequest(mathService, request);
    await writer.WriteLineAsync(response);
    Console.WriteLine($"Sent: {response}");

    listener.Stop();
}

static async Task RunClientAsync(string payload)
{
    using var client = new TcpClient();
    await client.ConnectAsync(IPAddress.Loopback, 5001);
    using var stream = client.GetStream();
    using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };
    using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);

    await writer.WriteLineAsync(payload);
    Console.WriteLine($"Sent: {payload}");

    var response = await reader.ReadLineAsync();
    Console.WriteLine($"Received: {response}");
}

static string EvaluateRequest(IBasicMathService mathService, string? request)
{
    if (string.IsNullOrWhiteSpace(request))
    {
        return "ERROR: empty request";
    }

    try
    {
        var parts = request.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
        {
            return "ERROR: expected format '2 + 3'";
        }

        var left = double.Parse(parts[0]);
        var op = parts[1];
        var right = double.Parse(parts[2]);

        return op switch
        {
            "+" => mathService.Add(left, right).Value.ToString(),
            "-" => mathService.Subtract(left, right).Value.ToString(),
            "*" => mathService.Multiply(left, right).Value.ToString(),
            "/" => mathService.Divide(left, right).Value.ToString(),
            _ => $"ERROR: unsupported operator '{op}'"
        };
    }
    catch (Exception ex)
    {
        return $"ERROR: {ex.Message}";
    }
}
