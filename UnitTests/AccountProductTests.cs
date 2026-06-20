using Domain.Entities;
using Domain.Exceptions;

namespace UnitTests;

public class AccountProductTests
{
    private static readonly Currency Aud = new("AUD", "Australian Dollar", "$");

    [Fact]
    public void Update_details_and_availability_mutate_product()
    {
        var product = CreateProduct();
        var from = DateTime.UtcNow.AddHours(-1);
        var to = DateTime.UtcNow.AddHours(1);

        product.UpdateDetails(" Updated product ", " Updated description ");
        product.SetAvailability(from, to);

        Assert.Equal("Updated product", product.Name);
        Assert.Equal("Updated description", product.Description);
        Assert.Equal(from, product.From);
        Assert.Equal(to, product.To);
        Assert.True(product.IsAvailableAt(DateTime.UtcNow));
    }

    [Fact]
    public void Set_availability_rejects_an_inverted_window()
    {
        var product = CreateProduct();
        var from = DateTime.UtcNow.AddDays(1);
        var to = DateTime.UtcNow;

        var exception = Assert.Throws<InvalidProductAvailabilityWindowException>(
            () => product.SetAvailability(from, to));

        Assert.Equal(DomainErrorCodes.AccountProduct.InvalidAvailabilityWindow, exception.Code);
        Assert.Equal("from", exception.ParameterName);
        Assert.Null(product.From);
        Assert.Null(product.To);
    }

    [Fact]
    public void Lifecycle_methods_change_product_status()
    {
        var product = CreateProduct();

        product.MarkPending();
        Assert.Equal(ProductStatus.Pending, product.Status);

        product.Activate();
        product.Deprecate();
        Assert.Equal(ProductStatus.Deprecated, product.Status);

        product.Disable();
        Assert.Equal(ProductStatus.Disabled, product.Status);

        product.Activate();
        Assert.Equal(ProductStatus.Active, product.Status);
    }

    [Theory]
    [InlineData(ProductStatus.Pending)]
    [InlineData(ProductStatus.Deprecated)]
    [InlineData(ProductStatus.Disabled)]
    public void Account_creation_rejects_an_inactive_product(ProductStatus status)
    {
        var product = CreateProduct();
        SetStatus(product, status);
        var owner = CreateOwner();

        var exception = Assert.Throws<AccountProductUnavailableException>(() => new Account(owner, product));

        Assert.Equal(DomainErrorCodes.Account.ProductUnavailable, exception.Code);
    }

    [Fact]
    public void Account_creation_rejects_a_product_outside_its_availability_window()
    {
        var product = CreateProduct();
        product.SetAvailability(DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2));
        var owner = CreateOwner();

        Assert.Throws<AccountProductUnavailableException>(() => new Account(owner, product));
    }

    private static AccountProduct CreateProduct() =>
        new("AUD-ACCOUNT", "AUD account", Aud);

    private static Person CreateOwner() =>
        new("Test", "Owner", $"{Guid.NewGuid()}@example.com", "0400000000");

    private static void SetStatus(AccountProduct product, ProductStatus status)
    {
        switch (status)
        {
            case ProductStatus.Active:
                product.Activate();
                break;
            case ProductStatus.Pending:
                product.MarkPending();
                break;
            case ProductStatus.Deprecated:
                product.Deprecate();
                break;
            case ProductStatus.Disabled:
                product.Disable();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(status), status, null);
        }
    }
}
