using System.Net;
using System.Net.Sockets;
using System.Text;
using BasicMath.Core.Abstractions;
using BasicMath.Core.DependencyInjection;
using BasicMath.Core.Enums;
using BasicMath.Core.Models;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddBasicMath();
var provider = services.BuildServiceProvider();
var mathService = provider.GetRequiredService<IBasicMathService>();

if (args.Length == 0)
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run --project Host/BasicMath.NetworkHost.csproj -- server");
    Console.WriteLine("  dotnet run --project Host/BasicMath.NetworkHost.csproj -- client \"2 + 3\"");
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

if (mode == "test")
{
    await RunBasicMathTestsAsync(mathService);
    return;
}

Console.WriteLine($"Unsupported mode '{args[0]}'");

async Task RunServerAsync(IBasicMathService mathService)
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

async Task RunClientAsync(string payload)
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

async Task RunBasicMathTestsAsync(IBasicMathService mathService)
{
    var cases = new[]
    {
        "2 + 3",
        "10 - 4",
        "6 * 7",
        "20 / 4",
        "9 / 3",
        "0 + 5",
        "5 - 5",
        "-3 * 2",
        "7 / 0",
        "sin 0",
        "cos 0",
        "tan 45 deg",
        "sin 30 deg"
    };

    foreach (var payload in cases)
    {
        var result = EvaluateRequest(mathService, payload);
        Console.WriteLine($"{payload} => {result}");
    }
}

string FormatResult(MathResult<double> result)
    => result.IsSuccess ? result.Value.ToString() : $"ERROR: {result.Error}";

string EvaluateRequest(IBasicMathService mathService, string? request)
{
    if (string.IsNullOrWhiteSpace(request))
    {
        return "ERROR: empty request";
    }

    try
    {
        var parts = request.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 3 && (parts[1] is "+" or "-" or "*" or "/"))
        {
            var left = double.Parse(parts[0]);
            var op = parts[1];
            var right = double.Parse(parts[2]);

            return FormatResult(op switch
            {
                "+" => mathService.Add(left, right),
                "-" => mathService.Subtract(left, right),
                "*" => mathService.Multiply(left, right),
                "/" => mathService.Divide(left, right),
                _ => throw new NotSupportedException($"unsupported operator '{op}'")
            });
        }

        if (parts.Length is 2 or 3)
        {
            var name = parts[0].ToLowerInvariant();
            if (name is "sin" or "cos" or "tan")
            {
                var value = double.Parse(parts[1]);
                var unitToken = parts.Length == 3 ? parts[2].ToLowerInvariant() : "rad";
                var angleUnit = unitToken is "deg" or "degree" ? AngleUnit.Degree : AngleUnit.Radian;

                return name switch
                {
                    "sin" => FormatResult(mathService.Sin(value, angleUnit)),
                    "cos" => FormatResult(mathService.Cos(value, angleUnit)),
                    "tan" => FormatResult(mathService.Tan(value, angleUnit)),
                    _ => $"ERROR: unsupported function '{name}'"
                };
            }
        }

        return "ERROR: expected format '2 + 3' or 'sin 0'";
    }
    catch (Exception ex)
    {
        return $"ERROR: {ex.Message}";
    }
}
