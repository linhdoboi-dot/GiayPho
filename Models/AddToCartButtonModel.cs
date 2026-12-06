namespace GiayPho.Models;

public record AddToCartButtonModel(int ProductId, string ProductName, int Price, string? SizeTarget = null, string? Image = null);
