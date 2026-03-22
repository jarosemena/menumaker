// Tests/Domain/Entities/UserTests.cs
public class UserTests
{
    private readonly Email _validEmail = Email.Create("user@example.com");
    private readonly Guid _validId = Guid.NewGuid();

    // --- Create ---

    [Fact]
    public void Create_WithValidData_ReturnsUser()
    {
        var user = User.Create(_validId, "Juan Pérez", _validEmail);

        Assert.Equal(_validId, user.Id);
        Assert.Equal("Juan Pérez", user.Name);
        Assert.Equal(_validEmail, user.Email);
        Assert.Null(user.PhotoUrl);
        Assert.Null(user.UpdatedAt);
    }

    [Fact]
    public void Create_TrimsName()
    {
        var user = User.Create(_validId, "  Juan  ", _validEmail);
        Assert.Equal("Juan", user.Name);
    }

    [Fact]
    public void Create_WithEmptyId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            User.Create(Guid.Empty, "Juan", _validEmail));
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            User.Create(_validId, "", _validEmail));
    }

    [Fact]
    public void Create_WithNameTooLong_ThrowsDomainException()
    {
        var longName = new string('a', 101);
        Assert.Throws<DomainException>(() =>
            User.Create(_validId, longName, _validEmail));
    }

    // --- UpdateProfile ---

    [Fact]
    public void UpdateProfile_WithValidData_UpdatesNameAndPhoto()
    {
        var user = User.Create(_validId, "Juan", _validEmail);

        user.UpdateProfile("Juan Actualizado", "https://cdn.example.com/photo.jpg");

        Assert.Equal("Juan Actualizado", user.Name);
        Assert.Equal("https://cdn.example.com/photo.jpg", user.PhotoUrl);
        Assert.NotNull(user.UpdatedAt);
    }

    [Fact]
    public void UpdateProfile_WithNullPhoto_ClearsPhotoUrl()
    {
        var user = User.Create(_validId, "Juan", _validEmail);
        user.UpdateProfile("Juan", "https://cdn.example.com/photo.jpg");

        user.UpdateProfile("Juan", null);

        Assert.Null(user.PhotoUrl);
    }

    [Fact]
    public void UpdateProfile_WithEmptyName_ThrowsDomainException()
    {
        var user = User.Create(_validId, "Juan", _validEmail);

        Assert.Throws<DomainException>(() =>
            user.UpdateProfile("", null));
    }

    [Fact]
    public void UpdateProfile_SetsUpdatedAt()
    {
        var user = User.Create(_validId, "Juan", _validEmail);
        Assert.Null(user.UpdatedAt);

        user.UpdateProfile("Nuevo Nombre", null);

        Assert.NotNull(user.UpdatedAt);
    }
}