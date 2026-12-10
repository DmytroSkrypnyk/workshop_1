using System.Net;
using System.Net.Sockets;
using System.Text;

using FluentResults;

using LeoHR.Server.Shared.Email;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LeoHR.Server.IntegrationTests;

// Email addresses and subjects (templates put the employee's name in them) are personal data and stay out of logs.
public sealed class SmtpLoggingTests
{
    private const string To = "jane.doe@example.com";
    private const string Cc = "john.smith@example.com";
    private const string Subject = "LeoHR notification: Promotion – Jane Doe";

    [Fact]
    public async Task A_failed_send_logs_no_address_or_subject()
    {
        RecordingLogger logger = new();
        SmtpHttpClient client = CreateClient(whitelistEnabled: false, logger);

        Result result = await client.SendAsync([To], Subject, "Body", cc: [Cc]);

        Assert.True(result.IsFailed);
        Assert.Contains(logger.Messages, m => m.Contains("Failed to send email to 1 recipients (+1 in CC)"));
        AssertNoPersonalData(logger);
    }

    [Theory]
    [InlineData("MAIL FROM")]
    [InlineData("RCPT TO")]
    public async Task A_rejected_address_logs_no_address_or_subject(string rejectedCommand)
    {
        await using RejectingSmtpServer server = new(rejectedCommand);
        RecordingLogger logger = new();
        SmtpHttpClient client = CreateClient(whitelistEnabled: false, logger, server.Port);

        Result result = await client.SendAsync([To], Subject, "Body", cc: [Cc]);

        Assert.True(result.IsFailed);
        Assert.Contains(logger.Messages, m => m.Contains("Failed to send email to 1 recipients (+1 in CC)"));
        AssertNoPersonalData(logger);
    }

    [Fact]
    public async Task Dropping_non_whitelisted_recipients_logs_no_address_or_subject()
    {
        RecordingLogger logger = new();
        SmtpHttpClient client = CreateClient(whitelistEnabled: true, logger);

        Result result = await client.SendAsync([To], Subject, "Body", cc: [Cc]);

        Assert.True(result.IsSuccess);
        Assert.Contains(logger.Messages, m => m.Contains("dropping 2 non-whitelisted recipients"));
        AssertNoPersonalData(logger);
    }

    [Fact]
    public async Task A_recipient_repeated_in_another_case_is_dropped_once()
    {
        RecordingLogger logger = new();
        SmtpHttpClient client = CreateClient(whitelistEnabled: true, logger);

        await client.SendAsync([To, To.ToUpperInvariant()], Subject, "Body");

        Assert.Contains(logger.Messages, m => m.Contains("dropping 1 non-whitelisted recipients"));
    }

    private static SmtpHttpClient CreateClient(bool whitelistEnabled, RecordingLogger logger, int port = 1)
    {
        EmailSettings settings = new()
        {
            From = "leohr@example.com",
            SmtpSettings = new SmtpSettings { Host = "127.0.0.1", Port = port, EnableSsl = false },
            WhitelistEnabled = whitelistEnabled,
            AppBaseUrl = "https://localhost",
        };
        return new SmtpHttpClient(Options.Create(settings), new EmptyWhitelist(), logger);
    }

    private static void AssertNoPersonalData(RecordingLogger logger)
    {
        Assert.NotEmpty(logger.Messages);
        Assert.All(logger.Messages, message =>
        {
            Assert.DoesNotContain("@", message, StringComparison.Ordinal);
            Assert.DoesNotContain("Jane Doe", message, StringComparison.OrdinalIgnoreCase);
        });
    }

    private sealed class EmptyWhitelist : IEmailWhitelist
    {
        public Task<IReadOnlySet<string>> GetAllowedAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }
    }

    private sealed class RecordingLogger : ILogger<SmtpHttpClient>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            string message = formatter(state, exception);
            Messages.Add(exception is null ? message : $"{message}\n{exception}");
        }
    }

    // Replies 550 to one command, quoting its address the way real relays do.
    private sealed class RejectingSmtpServer : IAsyncDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, 0);
        private readonly Task serving;

        public RejectingSmtpServer(string rejectedCommand)
        {
            listener.Start();
            Port = ((IPEndPoint)listener.LocalEndpoint).Port;
            serving = ServeAsync(rejectedCommand);
        }

        public int Port { get; }

        private async Task ServeAsync(string rejectedCommand)
        {
            using TcpClient client = await listener.AcceptTcpClientAsync();
            await using NetworkStream stream = client.GetStream();
            using StreamReader reader = new(stream, Encoding.ASCII);
            await using StreamWriter writer = new(stream, Encoding.ASCII) { NewLine = "\r\n", AutoFlush = true };

            await writer.WriteLineAsync("220 localhost ready");
            while (await reader.ReadLineAsync() is { } line)
            {
                if (line.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("221 bye");
                    return;
                }

                string reply = line.StartsWith(rejectedCommand, StringComparison.OrdinalIgnoreCase)
                    ? $"550 5.7.1 {line[(line.IndexOf(':') + 1)..].Trim()}: address rejected"
                    : "250 OK";
                await writer.WriteLineAsync(reply);
            }
        }

        public async ValueTask DisposeAsync()
        {
            listener.Stop();
            try
            {
                await serving;
            }
            catch (Exception ex) when (ex is SocketException or IOException or ObjectDisposedException)
            {
            }

            listener.Dispose();
        }
    }
}
