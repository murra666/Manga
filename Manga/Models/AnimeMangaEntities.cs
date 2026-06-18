using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;

namespace Manga.Models
{
    public class AnimeMangaEntities
    {
        public ObservableCollection<Role> Roles { get; } = new ObservableCollection<Role>();
        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();
        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();
        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public ObservableCollection<CartItem> CartItems { get; } = new ObservableCollection<CartItem>();
        public ObservableCollection<Favorite> Favorites { get; } = new ObservableCollection<Favorite>();
        public ObservableCollection<Genre> Genres { get; } = new ObservableCollection<Genre>();
        public ObservableCollection<Tag> Tags { get; } = new ObservableCollection<Tag>();
        public ObservableCollection<ProductTag> ProductTags { get; } = new ObservableCollection<ProductTag>();
        public ObservableCollection<Author> Authors { get; } = new ObservableCollection<Author>();
        public ObservableCollection<Publisher> Publishers { get; } = new ObservableCollection<Publisher>();
        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        public ObservableCollection<OrderItem> OrderItems { get; } = new ObservableCollection<OrderItem>();
        public ObservableCollection<Payment> Payments { get; } = new ObservableCollection<Payment>();
        public ObservableCollection<Review> Reviews { get; } = new ObservableCollection<Review>();
        public ObservableCollection<Notification> Notifications { get; } = new ObservableCollection<Notification>();
        public string ConnectionString => ConfigurationManager.ConnectionStrings["AnimeMangaEntities"]?.ConnectionString;

        public AnimeMangaEntities()
        {
            Seed();
        }

        private void Seed()
        {
            Roles.Add(new Role { ID = 1, Name = "Администратор" });
            Roles.Add(new Role { ID = 2, Name = "Пользователь" });
            Users.Add(new User { ID = 1, Name = "Admin", Login = "admin", Password = "admin", Mail = "admin@mail.ru", Phone = "+70000000000", RoleID = 1, Role = Roles.First() });
            Users.Add(new User { ID = 2, Name = "User", Login = "user", Password = "user", Mail = "user@mail.ru", Phone = "+71111111111", RoleID = 2, Role = Roles.Last() });
            Users.Add(new User { ID = 3, Name = "Polka", Login = "polka", Password = "polka", Mail = "polka@mail.ru", Phone = "+72222222222", RoleID = 2, Role = Roles.Last() });
            Categories.Add(new Category { ID = 1, Name = "Манга" });
            Categories.Add(new Category { ID = 2, Name = "Аниме" });
            Categories.Add(new Category { ID = 3, Name = "Ранобэ" });
            Categories.Add(new Category { ID = 4, Name = "Фигурки" });
            Products.Add(new Product { ID = 1, Name = "Берсерк", Description = "Темное фэнтези", Price = 990, CategoryID = 1, Category = Categories[0], Tags = "сэйнэн,фэнтези", Image = "berserk.png", CreatedAt = DateTime.Now.AddDays(-5) });
            Products.Add(new Product { ID = 2, Name = "Наруто", Description = "История ниндзя", Price = 750, CategoryID = 1, Category = Categories[0], Tags = "сё'нен,приключения", Image = "naruto.png", CreatedAt = DateTime.Now.AddDays(-2) });
            Products.Add(new Product { ID = 3, Name = "Евангелион", Description = "Культовое аниме", Price = 1200, CategoryID = 2, Category = Categories[1], Tags = "меха,драма", Image = "evangelion.png", CreatedAt = DateTime.Now.AddDays(-1) });
        }

        public int SaveChanges()
        {
            return 1;
        }

        public int NextUserId() => Users.Count == 0 ? 1 : Users.Max(x => x.ID) + 1;
        public int NextProductId() => Products.Count == 0 ? 1 : Products.Max(x => x.ID) + 1;
        public int NextCartId() => CartItems.Count == 0 ? 1 : CartItems.Max(x => x.ID) + 1;
        public int NextFavoriteId() => Favorites.Count == 0 ? 1 : Favorites.Max(x => x.ID) + 1;
        public int NextOrderId() => Orders.Count == 0 ? 1 : Orders.Max(x => x.ID) + 1;
        public int NextOrderItemId() => OrderItems.Count == 0 ? 1 : OrderItems.Max(x => x.ID) + 1;
        public int NextPaymentId() => Payments.Count == 0 ? 1 : Payments.Max(x => x.ID) + 1;
        public int NextNotificationId() => Notifications.Count == 0 ? 1 : Notifications.Max(x => x.ID) + 1;
    }

    public class Role { public int ID { get; set; } public string Name { get; set; } }
    public class User
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime? BirthDate { get; set; }
        public int Experience { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Mail { get; set; }
        public string Phone { get; set; }
        public int RoleID { get; set; }
        public Role Role { get; set; }
    }
    public class Category { public int ID { get; set; } public string Name { get; set; } public override string ToString() => Name; }
    public class Product
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public int CategoryID { get; set; }
        public Category Category { get; set; }
        public string Tags { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CategoryName => Category?.Name;
    }
    public class CartItem { public int ID { get; set; } public int UserID { get; set; } public int ProductID { get; set; } public Product Product { get; set; } public int Quantity { get; set; } = 1; }
    public class Favorite { public int ID { get; set; } public int UserID { get; set; } public int ProductID { get; set; } public Product Product { get; set; } }
    public class Genre { public int ID { get; set; } public string Name { get; set; } }
    public class Tag { public int ID { get; set; } public string Name { get; set; } }
    public class ProductTag { public int ID { get; set; } public int ProductID { get; set; } public int TagID { get; set; } }
    public class Author { public int ID { get; set; } public string Name { get; set; } }
    public class Publisher { public int ID { get; set; } public string Name { get; set; } }
    public class Order { public int ID { get; set; } public int UserID { get; set; } public DateTime CreatedAt { get; set; } public decimal Total { get; set; } }
    public class OrderItem { public int ID { get; set; } public int OrderID { get; set; } public int ProductID { get; set; } public int Quantity { get; set; } public decimal Price { get; set; } }
    public class Payment { public int ID { get; set; } public int OrderID { get; set; } public string Status { get; set; } }
    public class Review { public int ID { get; set; } public int UserID { get; set; } public int ProductID { get; set; } public int Rating { get; set; } public string Text { get; set; } }
    public class Notification { public int ID { get; set; } public int UserID { get; set; } public string Text { get; set; } public bool IsRead { get; set; } }
}
