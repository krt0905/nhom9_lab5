using EmailClient.Models;
using EmailClient.Services;
using Xunit;

namespace EmailClient.Tests;

public sealed class EmailAccountTests
{
    [Fact]
    public void ClearSecretRemovesPassword()
    {
        var account = new EmailAccount("test@example.invalid", "not-a-real-secret");

        account.ClearSecret();

        Assert.Equal(string.Empty, account.AppPassword);
    }

    [Theory]
    [InlineData("student@example.com")]
    [InlineData("user.name+lab@example.co.uk")]
    public void AcceptsValidEmailAddresses(string value)
    {
        Assert.True(EmailAddressValidator.IsValid(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData("student@@example.com")]
    [InlineData("student@.com")]
    [InlineData("student@example")]
    [InlineData("student name@example.com")]
    public void RejectsMalformedEmailAddresses(string value)
    {
        Assert.False(EmailAddressValidator.IsValid(value));
    }
}
