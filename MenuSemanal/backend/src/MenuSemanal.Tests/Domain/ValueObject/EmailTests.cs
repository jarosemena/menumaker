// Tests/Domain/ValueObjects/EmailTests.cs

public class EmailTests
{
    [Fact]
    public void Create_ValidEmail_ReturnsInstance()
    {
        var email = Email.Create("test@example.com");
        Assert.Equal("test@example.com", email.Value);
    }

    [Fact]
    public void Create_EmailIsNormalized_ToLowercase()
    {
        var email = Email.Create("Test@Example.COM");
        Assert.Equal("test@example.com", email.Value);
    }

    [Fact]
    public void Create_EmptyEmail_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Email.Create(""));
    }

    [Fact]
    public void Create_InvalidFormat_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Email.Create("not-an-email"));
    }

    [Fact]
    public void TwoEmailsWithSameValue_AreEqual()
    {
        var email1 = Email.Create("test@example.com");
        var email2 = Email.Create("test@example.com");
        Assert.Equal(email1, email2);
    }

    [Fact]
    public void TwoEmailsWithDifferentValues_AreNotEqual()
    {
        var email1 = Email.Create("a@example.com");
        var email2 = Email.Create("b@example.com");
        Assert.NotEqual(email1, email2);
    }
}