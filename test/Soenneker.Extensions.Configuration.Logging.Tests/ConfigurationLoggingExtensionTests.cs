using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Serilog.Events;
using System.Threading;

namespace Soenneker.Extensions.Configuration.Logging.Tests;

public sealed class ConfigurationLoggingExtensionTests
{
    [Test]
    public void Combined_names_do_not_silently_select_an_unrelated_level()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Log:Levels:Default"] = "Debug, Information" })
            .Build();

        Assert.Throws<InvalidOperationException>(() => configuration.GetLogEventLevel());
    }

    [Test]
    public async ValueTask Missing_configuration_defaults_to_information(CancellationToken cancellationToken)
    {
        IConfiguration configuration = new ConfigurationBuilder().Build();

        await Assert.That(configuration.GetLogEventLevel()).IsEqualTo(LogEventLevel.Information);
    }

    [Test]
    public async ValueTask Legacy_configuration_is_supported_case_insensitively(CancellationToken cancellationToken)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Log:DefaultLogLevel"] = "warning" })
            .Build();

        await Assert.That(configuration.GetLogEventLevel()).IsEqualTo(LogEventLevel.Warning);
    }

    [Test]
    public void Invalid_primary_configuration_does_not_fall_back_to_legacy_value()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Log:Levels:Default"] = "Info",
                ["Log:DefaultLogLevel"] = "Warning"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() => configuration.GetLogEventLevel());
    }

    [Test]
    public void Single_digit_levels_follow_serilog_values()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        for (int i = 0; i <= 5; i++)
        {
            config["Log:Levels:Default"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (config.GetLogEventLevel() != (LogEventLevel)i)
                throw new InvalidOperationException("Incorrect log level.");
        }

        config["Log:Levels:Default"] = "6";
        Assert.Throws<InvalidOperationException>(() => config.GetLogEventLevel());
    }
}
