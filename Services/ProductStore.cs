using GiayPho.Data;
using GiayPho.Models;
using Microsoft.EntityFrameworkCore;

namespace GiayPho.Services;

public sealed class ProductStore(IDbContextFactory<GiayPhoDbContext> contextFactory)
{
    public IReadOnlyList<Shoe> All
    {
        get
        {
            using var db = contextFactory.CreateDbContext();
            return db.Products.AsNoTracking().Include(product => product.Sizes)
                .OrderBy(product => product.Id)
                .AsEnumerable()
                .Select(ToShoe)
                .ToArray();
        }
    }

    public Shoe? Find(int id)
    {
        using var db = contextFactory.CreateDbContext();
        var product = db.Products.AsNoTracking().Include(item => item.Sizes)
            .SingleOrDefault(item => item.Id == id);
        return product is null ? null : ToShoe(product);
    }

    public void Add(ProductFormModel model, string image)
    {
        using var db = contextFactory.CreateDbContext();
        db.Products.Add(ToEntity(model, image));
        db.SaveChanges();
    }

    public bool Update(ProductFormModel model, string image)
    {
        using var db = contextFactory.CreateDbContext();
        var product = db.Products.Include(item => item.Sizes).SingleOrDefault(item => item.Id == model.Id);
        if (product is null) return false;

        product.Name = model.Name.Trim();
        product.Category = model.Category.Trim();
        product.Description = model.Description.Trim();
        product.OldPrice = model.OldPrice;
        product.Price = GetStoredPrice(model);
        product.Image = image.Trim();
        product.Brand = model.Brand.Trim();
        product.Gender = model.Gender;
        db.ProductSizes.RemoveRange(product.Sizes);
        product.Sizes = model.Sizes.Distinct().Order()
            .Select(size => new ProductSizeEntity { ProductId = product.Id, Size = size })
            .ToList();
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var db = contextFactory.CreateDbContext();
        var product = db.Products.SingleOrDefault(item => item.Id == id);
        if (product is null) return false;
        db.Products.Remove(product);
        db.SaveChanges();
        return true;
    }

    private static Shoe ToShoe(ProductEntity product) => new(
        product.Id, product.Name, product.Category, product.Description,
        product.OldPrice, product.Price, product.Image)
    {
        Brand = product.Brand,
        Gender = product.Gender,
        Sizes = product.Sizes.Select(size => size.Size).Order().ToArray()
    };

    private static ProductEntity ToEntity(ProductFormModel model, string image) => new()
    {
        Name = model.Name.Trim(),
        Category = model.Category.Trim(),
        Description = model.Description.Trim(),
        OldPrice = model.OldPrice,
        Price = GetStoredPrice(model),
        Image = image.Trim(),
        Brand = model.Brand.Trim(),
        Gender = model.Gender,
        Sizes = model.Sizes.Distinct().Order()
            .Select(size => new ProductSizeEntity { Size = size })
            .ToList()
    };

    private static int GetStoredPrice(ProductFormModel model) =>
        model.Price is null or 0 ? model.OldPrice : model.Price.Value;
}
