// Tests/Application/Commands/Tenant/CreateTenantCommandHandlerTests.cs
using Moq;
using MenuSemanal.Application.Commands.Tenant;
using MenuSemanal.Domain.Enums;
using MenuSemanal.Domain.Interfaces;

public class CreateTenantCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _tenantRepoMock;
    private readonly Mock<ITenantUserRepository> _tenantUserRepoMock;
    private readonly CreateTenantCommandHandler _handler;

    public CreateTenantCommandHandlerTests()
    {
        _tenantRepoMock = new Mock<ITenantRepository>();
        _tenantUserRepoMock = new Mock<ITenantUserRepository>();
        _handler = new CreateTenantCommandHandler(_tenantRepoMock.Object, _tenantUserRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidData_CreatesTenantAndAssignsOwner()
    {
        var command = new CreateTenantCommand(Guid.NewGuid(), "Mi Restaurante", "mi-restaurante");
        _tenantRepoMock.Setup(x => x.SlugExistsAsync("mi-restaurante", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result);
        
        _tenantRepoMock.Verify(x => x.AddAsync(It.Is<global::Tenant>(t => t.Id == result && t.Name == "Mi Restaurante" && t.Slug.Value == "mi-restaurante"), It.IsAny<CancellationToken>()), Times.Once);
        _tenantUserRepoMock.Verify(x => x.AddUserToTenantAsync(result, command.UserId, TenantRole.Owner, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SlugAlreadyExists_ThrowsInvalidOperationException()
    {
        var command = new CreateTenantCommand(Guid.NewGuid(), "Otro Restaurante", "slug-existente");
        _tenantRepoMock.Setup(x => x.SlugExistsAsync("slug-existente", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(command, CancellationToken.None));
        
        Assert.Contains("already taken", ex.Message);
        
        _tenantRepoMock.Verify(x => x.AddAsync(It.IsAny<global::Tenant>(), It.IsAny<CancellationToken>()), Times.Never);
        _tenantUserRepoMock.Verify(x => x.AddUserToTenantAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<TenantRole>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
