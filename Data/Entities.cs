namespace GiayPho.Data;

public sealed class ProductEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public int OldPrice { get; set; }
    public int Price { get; set; }
    public string Image { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Gender { get; set; } = "";
    public List<ProductSizeEntity> Sizes { get; set; } = [];
}

public sealed class ProductSizeEntity
{
    public int ProductId { get; set; }
    public int Size { get; set; }
    public ProductEntity Product { get; set; } = null!;
}

public sealed class AccountEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
}

public sealed class OrderEntity
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public long TotalAmount { get; set; }
    public string Status { get; set; } = "New";
    public List<OrderItemEntity> Items { get; set; } = [];
}

public sealed class OrderItemEntity
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int? Size { get; set; }
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public ProductEntity? Product { get; set; }
}
