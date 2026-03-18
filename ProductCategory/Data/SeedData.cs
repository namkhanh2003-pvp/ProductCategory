using ProductCategory.Models;

namespace ProductCategory.Data
{
    public class SeedData
    {
        //Gia lap csdl voi 2 category 
        public static List<Category> Categories = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Dien thoai" },
            new Category { CategoryId = 2, CategoryName = "Laptop" },
            new Category { CategoryId = 3, CategoryName = "may giat" },
            new Category { CategoryId = 4, CategoryName = "tu lanh" },
            new Category { CategoryId = 5, CategoryName = "tivi" },
            new Category { CategoryId = 6, CategoryName = "may anh" },
            new Category { CategoryId = 7, CategoryName = "tai nghe" },
            new Category { CategoryId = 8, CategoryName = "loa" },
            new Category { CategoryId = 9, CategoryName = "ban phim" },
            new Category { CategoryId = 10, CategoryName = "thit ca"},
            new Category { CategoryId = 11, CategoryName = "thit bo" },
             new Category { CategoryId = 12, CategoryName = "thit ga" },
              new Category { CategoryId = 13, CategoryName = "thit lon" },
               new Category { CategoryId = 14, CategoryName = "thit heo" },
                new Category { CategoryId = 15, CategoryName = "thit vit" },
                 new Category { CategoryId = 16, CategoryName = "thit ngan" },
                  new Category { CategoryId = 17, CategoryName = "thit de" },
                   new Category { CategoryId = 18, CategoryName = "thit trau" },
                    new Category { CategoryId = 19, CategoryName = "thit bo vien" },
                     new Category { CategoryId = 20, CategoryName = "thit ca vien" },
        };
        public static List<Product> Products = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "iPhone 13", ProductPrice = 999.99m, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Samsung Galaxy S21", ProductPrice = 899.99m, CategoryId = 1 },
            new Product { ProductId = 3, ProductName = "MacBook Pro", ProductPrice = 1999.99m, CategoryId = 2 },
            new Product { ProductId = 4, ProductName = "Dell XPS 13", ProductPrice = 1499.99m, CategoryId = 2 },
            new Product { ProductId = 5, ProductName = "may giat LG", ProductPrice = 500.00m, CategoryId = 3 },
            new Product { ProductId = 6, ProductName = "may giat Samsung", ProductPrice = 450.00m, CategoryId = 3 },
            new Product { ProductId = 7, ProductName = "tu lanh Panasonic", ProductPrice = 800.00m, CategoryId = 4 },
            new Product { ProductId = 8, ProductName = "tu dong lamh Samsung", ProductPrice = 750.00m, CategoryId = 4 },
            new Product { ProductId = 9, ProductName = "thit ca ", ProductPrice = 1200.00m, CategoryId = 10 },
            new Product { ProductId = 10, ProductName = "thit bo", ProductPrice = 1500.00m, CategoryId = 11 },

        };
    }
}
