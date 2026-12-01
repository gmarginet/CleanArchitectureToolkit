using System.Diagnostics.Metrics;
using Cat.EventProcessor.Abstractions;
using Cat.EventProcessor.Extensions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.EventProcessor.Tests;

/// <summary>
/// The counter and the histogram of the meter <c>Cat.EventProcessor</c>.
/// The meter is static, so a test only looks at the measurements of its own message type.
/// </summary>
[TestFixture]
[NonParallelizable]
public class MetricsTests
{
    private MeterListener _listener = null!;
    private List<(string Instrument, double Value, Dictionary<string, object?> Tags)> _measurements = null!;
    private FakeServiceRequestProcessor _processor = null!;
    private ServiceProvider _provider = null!;

    [SetUp]
    public void SetUp()
    {
        _measurements = [];
        _listener = new MeterListener
        {
            InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == CatEventProcessorTelemetry.SourceName)
                {
                    listener.EnableMeasurementEvents(instrument);
                }
            }
        };
        _listener.SetMeasurementEventCallback<long>((instrument, value, tags, _) => Add(instrument, value, tags));
        _listener.SetMeasurementEventCallback<double>((instrument, value, tags, _) => Add(instrument, value, tags));
        _listener.Start();

        _processor = new FakeServiceRequestProcessor();
        var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services.AddScoped<ICatServiceRequestProcessor>(_ => _processor);
        services.AddCatEventProcessor(new ConfigurationBuilder().Build(), builder => builder
            .Receive<MeteredMessage>(options => options.ConfigurationName = "Metered"));
        _provider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        _listener.Dispose();
        _provider.Dispose();
    }

    private void Add(Instrument instrument, double value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        var copy = new Dictionary<string, object?>();
        foreach (var tag in tags)
        {
            copy[tag.Key] = tag.Value;
        }

        if (Equals(copy.GetValueOrDefault("type"), "Metered"))
        {
            lock (_measurements)
            {
                _measurements.Add((instrument.Name, value, copy));
            }
        }
    }

    private Task<CatSettlementResult> ReceiveAsync(byte[] body) =>
        _provider.GetRequiredService<ICatMessageReceiver>().ReceiveAsync(typeof(MeteredMessage),
            new CatIncomingMessage { Body = body, ContentType = "application/json", MessageId = "message-1" });

    [Test]
    public async Task Receive_CountsACompletedMessageWithItsConfigurationNameAndRecordsTheDuration()
    {
        await ReceiveAsync(Json.Of(new { code = "A" }));

        var count = _measurements.Single(m => m.Instrument == CatEventProcessorTelemetry.MessagesName);
        Assert.That(count.Value, Is.EqualTo(1));
        Assert.That(count.Tags["settlement"], Is.EqualTo("Complete"));
        var duration = _measurements.Single(m => m.Instrument == CatEventProcessorTelemetry.DurationName);
        Assert.That(duration.Value, Is.GreaterThanOrEqualTo(0));
        Assert.That(duration.Tags["settlement"], Is.EqualTo("Complete"));
    }

    [Test]
    public async Task Receive_CountsAnAbandonedMessageWithoutTheReason()
    {
        _processor.Respond = _ => CatResponse.InternalServerError(new FakeError("DEM-ORD-2001", "The database is down."));

        await ReceiveAsync(Json.Of(new { code = "A" }));

        var count = _measurements.Single(m => m.Instrument == CatEventProcessorTelemetry.MessagesName);
        Assert.That(count.Tags["settlement"], Is.EqualTo("Abandon"));
        Assert.That(count.Tags.Keys, Is.EquivalentTo(new[] { "type", "settlement" }));
    }

    [Test]
    public async Task Receive_CountsAMessageThatCannotBeRead()
    {
        await ReceiveAsync("not json"u8.ToArray());

        var count = _measurements.Single(m => m.Instrument == CatEventProcessorTelemetry.MessagesName);
        Assert.That(count.Tags["settlement"], Is.EqualTo("DeadLetter"));
    }

    public class MeteredMessage : Cat.Messaging.Abstractions.CatEventMessage, ICatServiceRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}
