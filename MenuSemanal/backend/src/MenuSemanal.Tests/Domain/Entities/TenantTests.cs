// Tests/Domain/Entities/TenantTests.cs
using MenuSemanal.Domain.Enums;

public class TenantTests
{
    private readonly Slug _validSlug = Slug.Create("my-home");
    private readonly Guid _validId = Guid.NewGuid();

    // --- Create ---

    [Fact]
    public void Create_WithValidData_ReturnsTenant()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug);

        Assert.Equal(_validId, tenant.Id);
        Assert.Equal("Mi Hogar", tenant.Name);
        Assert.Equal(_validSlug, tenant.Slug);
        Assert.Equal(TenantPlan.Free, tenant.Plan); // Default plan
        Assert.Null(tenant.CustomDomain);
        Assert.Null(tenant.UpdatedAt);
    }

    [Fact]
    public void Create_TrimsName()
    {
        var tenant = Tenant.Create(_validId, "  Mi Hogar  ", _validSlug);
        Assert.Equal("Mi Hogar", tenant.Name);
    }

    [Fact]
    public void Create_WithEmptyId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Tenant.Create(Guid.Empty, "Hogar", _validSlug));
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Tenant.Create(_validId, "", _validSlug));
    }

    [Fact]
    public void Create_WithNameTooLong_ThrowsDomainException()
    {
        var longName = new string('a', 101);
        Assert.Throws<DomainException>(() =>
            Tenant.Create(_validId, longName, _validSlug));
    }

    // --- UpdateName ---

    [Fact]
    public void UpdateName_WithValidData_UpdatesNameAndSetsUpdatedAt()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug);

        tenant.UpdateName("Hogar Actualizado");

        Assert.Equal("Hogar Actualizado", tenant.Name);
        Assert.NotNull(tenant.UpdatedAt);
    }

    [Fact]
    public void UpdateName_WithEmptyName_ThrowsDomainException()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug);

        Assert.Throws<DomainException>(() =>
            tenant.UpdateName(""));
    }

    // --- SetCustomDomain ---

    [Fact]
    public void SetCustomDomain_WithValidDomain_UpdatesCustomDomain()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug, TenantPlan.Premium);

        tenant.SetCustomDomain("mihogar.com");

        Assert.Equal("mihogar.com", tenant.CustomDomain);
        Assert.NotNull(tenant.UpdatedAt);
    }

    [Fact]
    public void SetCustomDomain_WithInvalidDomainFormat_ThrowsDomainException()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug, TenantPlan.Premium);

        Assert.Throws<DomainException>(() =>
            tenant.SetCustomDomain("invalid domain..com"));
    }

    [Fact]
    public void SetCustomDomain_ToNull_ClearsCustomDomain()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug, TenantPlan.Premium);
        tenant.SetCustomDomain("mihogar.com");

        tenant.SetCustomDomain(null);

        Assert.Null(tenant.CustomDomain);
    }

    // --- UpgradePlan ---

    [Fact]
    public void UpgradePlan_UpdatesPlan()
    {
        var tenant = Tenant.Create(_validId, "Mi Hogar", _validSlug, TenantPlan.Free);

        tenant.UpgradePlan(TenantPlan.Premium);

        Assert.Equal(TenantPlan.Premium, tenant.Plan);
        Assert.NotNull(tenant.UpdatedAt);
    }
}
