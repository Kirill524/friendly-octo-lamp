//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//Створити за допомогою EF Core code first бд інтернет магазину. Спроектувати взаємодії таблиць на основі розетки.

//Проект спочатку зробити через код-конвенцію залити на гіт, а потім в інший репозиторій 
//Залити це же проект з дата-анотаціями



using System;

namespace RozetkaShop
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();
    }

    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new();
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
    }

    public class ShopContext : DbContext
    {
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=RozetkaShopDb;Trusted_Connection=True;");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new ShopContext())
            {
                db.Database.EnsureCreated();

                if (!db.Categories.Any())
                {
                    var cat = new Category { Name = "Электроника" };
                    var user = new User { Email = "test@shop.com" };
                    var prod = new Product { Title = "Смартфон", Price = 15000, Category = cat };

                    db.Orders.Add(new Order { User = user });
                    db.Products.Add(prod);
                    db.SaveChanges();
                }

                var data = db.Products.Include(p => p.Category).ToList();
                foreach (var p in data)
                {
                    Console.WriteLine($"{p.Category.Name}: {p.Title} - {p.Price} UAH");
                }
            }
            Console.ReadKey();
        }
    }
}