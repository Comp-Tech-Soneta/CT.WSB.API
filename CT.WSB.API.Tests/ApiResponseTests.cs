using System;
using CT.WSB.API;
using NUnit.Framework;

namespace CT.WSB.API.Tests;

[TestFixture]
public class ApiResponseTests
{
    // These methods do not use the Session-dependent implementation.
    private static WSBAPI CreateApi() => new WSBAPI(null);

    [Test]
    [Description("Sprawdza opakowanie poprawnego wyniku API wraz z komunikatem.")]
    public void WrapResult_ShouldReturnSuccessAndPayload()
    {
        var response = CreateApi().WrapResult("test", "gotowe");
        Assert.Multiple(() =>
        {
            Assert.That(response.Status, Is.EqualTo("OK"));
            Assert.That(response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Object, Is.EqualTo("test"));
            Assert.That(response.Message, Is.EqualTo("gotowe"));
        });
    }

    [Test]
    [Description("Sprawdza konwersję wyjątku na odpowiedź błędu API.")]
    public void ExecuteSafely_ShouldReturnErrorWhenActionThrows()
    {
        var response = CreateApi().ExecuteSafely<string>(() => throw new InvalidOperationException("synthetic-test-error"));
        Assert.Multiple(() =>
        {
            Assert.That(response.Status, Is.EqualTo("Error"));
            Assert.That(response.StatusCode, Is.EqualTo(500));
            Assert.That(response.Object, Is.Null);
            Assert.That(response.Message, Does.Contain("synthetic-test-error"));
        });
    }

    [Test]
    [Description("Sprawdza przekazanie wyniku i komunikatu generowanego na jego podstawie.")]
    public void ExecuteSafely_ShouldPassResultToMessageHandler()
    {
        var response = CreateApi().ExecuteSafely(() => 42, value => $"value={value}");
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Object, Is.EqualTo(42));
            Assert.That(response.Message, Is.EqualTo("value=42"));
        });
    }
}
