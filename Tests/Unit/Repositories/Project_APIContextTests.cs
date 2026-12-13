using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Tests.Unit.Repositories;

/// <summary>Checks the model configured in OnModelCreating without connecting to a database.</summary>
public class Project_APIContextTests : IDisposable
{
    private readonly Project_APIContext _context = new(
        new DbContextOptionsBuilder<Project_APIContext>()
            .UseSqlServer("Server=unused;Database=unused")
            .Options);

    public void Dispose() => _context.Dispose();

    private IProperty Property<TEntity>(string name) =>
        _context.Model.FindEntityType(typeof(TEntity))!.FindProperty(name)!;

    [Theory]
    [InlineData(typeof(User), "Id", "ID")]
    [InlineData(typeof(Category), "Id", "ID")]
    [InlineData(typeof(Product), "Id", "ID")]
    [InlineData(typeof(Product), "CategoryId", "CategoryID")]
    [InlineData(typeof(Order), "Id", "ID")]
    [InlineData(typeof(Order), "UserId", "UserID")]
    [InlineData(typeof(OrderItem), "OrderItemId", "OrderItemID")]
    [InlineData(typeof(OrderItem), "OrderId", "OrderID")]
    [InlineData(typeof(OrderItem), "ProductId", "ProductID")]
    public void Columns_AreMappedToTheDatabaseNames(Type entity, string property, string column)
    {
        IProperty mapped = _context.Model.FindEntityType(entity)!.FindProperty(property)!;

        Assert.Equal(column, mapped.GetColumnName());
    }

    [Fact]
    public void ProductPrice_IsStoredAsMoney()
    {
        Assert.Equal("money", Property<Product>("Price").GetColumnType());
    }

    [Fact]
    public void OrderDate_IsStoredAsDatetime()
    {
        Assert.Equal("datetime", Property<Order>("OrderDate").GetColumnType());
    }

    [Theory]
    [InlineData(typeof(Order), "Id")]
    [InlineData(typeof(OrderItem), "OrderItemId")]
    public void OrderKeys_AreGeneratedByTheDatabase(Type entity, string key)
    {
        IProperty property = _context.Model.FindEntityType(entity)!.FindProperty(key)!;

        Assert.Equal(ValueGenerated.OnAdd, property.ValueGenerated);
    }

    [Theory]
    [InlineData(typeof(User), "Email")]
    [InlineData(typeof(User), "Password")]
    [InlineData(typeof(Category), "CategoryName")]
    [InlineData(typeof(Product), "ProductName")]
    public void RequiredColumns_AreNotNullable(Type entity, string property)
    {
        Assert.False(_context.Model.FindEntityType(entity)!.FindProperty(property)!.IsNullable);
    }

    [Fact]
    public void OrderItems_BelongToTheirOrder()
    {
        IForeignKey foreignKey = _context.Model.FindEntityType(typeof(OrderItem))!.GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(Order));

        Assert.Equal("FK_OrderItems_Orders", foreignKey.GetConstraintName());
    }
}
