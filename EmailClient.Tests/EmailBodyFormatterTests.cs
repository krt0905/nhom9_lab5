using EmailClient.Services;
using MimeKit;
using Xunit;

namespace EmailClient.Tests;

public sealed class EmailBodyFormatterTests
{
    [Fact]
    public void UsesPlainTextBeforeHtml()
    {
        var message = new MimeMessage();
        message.Body = new BodyBuilder
        {
            TextBody = "Xin chào ti?ng Vi?t",
            HtmlBody = "<p>Wrong body</p>"
        }.ToMessageBody();

        Assert.Equal("Xin chào ti?ng Vi?t", EmailBodyFormatter.ToPlainText(message));
    }

    [Fact]
    public void ConvertsHtmlWithoutExecutingOrShowingMarkup()
    {
        string result = EmailBodyFormatter.HtmlToPlainText(
            "<h1>Tiêu ??</h1><p>Hello &amp; world<br>line</p><script>alert('x')</script><style>.x{}</style>");

        Assert.Equal("Tiêu ??\nHello & world\nline", result);
        Assert.DoesNotContain("script", result, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ReturnsSafePlaceholderForEmptyBody()
    {
        var message = new MimeMessage();

        Assert.Equal("(This message has no readable text body.)", EmailBodyFormatter.ToPlainText(message));
    }

    [Fact]
    public void HandlesMultipartTextAndAttachment()
    {
        var builder = new BodyBuilder { TextBody = "Body" };
        builder.Attachments.Add("d?u tên.txt", new MemoryStream(new byte[] { 1, 2, 3 }));
        var message = new MimeMessage { Body = builder.ToMessageBody() };

        Assert.Equal("Body", EmailBodyFormatter.ToPlainText(message));
        Assert.Single(message.Attachments);
        Assert.Equal("d?u tên.txt", message.Attachments.First().ContentDisposition?.FileName);
    }
}
