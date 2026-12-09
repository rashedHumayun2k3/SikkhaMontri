using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SikkhaMontri.BuildingBlocks.Text;

namespace SikkhaMontri.Modules.Identity.Infrastructure.Sms;

/// <summary>SMS gateway. Only a fake exists until a provider is chosen (docs/system-architecture.md "Accounts and keys").</summary>
public interface ISmsSender
{
    Task SendOtpAsync(string phone, string code, CancellationToken ct);
}

/// <summary>Local and test runs: keeps messages in memory instead of sending. Never logs the code.</summary>
public sealed class FakeSmsSender(DevSmsOutbox outbox, ILogger<FakeSmsSender> logger) : ISmsSender
{
    public Task SendOtpAsync(string phone, string code, CancellationToken ct)
    {
        outbox.Add(phone, code);
        logger.LogInformation("Fake SMS: OTP for {Phone} kept in the dev outbox", BdPhone.Mask(phone));
        return Task.CompletedTask;
    }
}

/// <summary>Last OTPs sent by the fake sender. Read only by tests and the Development-only /dev/sms-outbox endpoint.</summary>
public sealed class DevSmsOutbox
{
    private readonly ConcurrentQueue<DevSms> _messages = new();

    public void Add(string phone, string code)
    {
        _messages.Enqueue(new DevSms(phone, code, DateTime.UtcNow));
        while (_messages.Count > 50) _messages.TryDequeue(out _);
    }

    public IReadOnlyList<DevSms> Latest() => _messages.Reverse().ToList();

    public string? LatestCodeFor(string phone) => _messages.Reverse().FirstOrDefault(m => m.Phone == phone)?.Code;
}

public sealed record DevSms(string Phone, string Code, DateTime SentAt);
