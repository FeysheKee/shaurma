using Microsoft.EntityFrameworkCore;
using Lavash.Models;

namespace Lavash;

public class LavashContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderType> OrderTypes => Set<OrderType>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=lavash.db");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>()
            .HasKey(x => new { x.OrderId, x.ProductId });

        modelBuilder.Entity<Customer>()
            .HasIndex(x => x.Phone)
            .IsUnique();

//Связи товаров 

modelBuilder.Entity<Order>()
    .HasOne<Customer>()
    .WithMany()
    .HasForeignKey(x => x.CustomerId);

modelBuilder.Entity<Order>()
    .HasOne<Employee>()
    .WithMany()
    .HasForeignKey(x => x.EmployeeId);

modelBuilder.Entity<Order>()
    .HasOne<OrderType>()
    .WithMany()
    .HasForeignKey(x => x.OrderTypeId);

modelBuilder.Entity<Order>()
    .HasOne<OrderStatus>()
    .WithMany()
    .HasForeignKey(x => x.OrderStatusId);

modelBuilder.Entity<Order>()
    .HasOne<PaymentMethod>()
    .WithMany()
    .HasForeignKey(x => x.PaymentMethodId);

//Связи товаров и позиций заказа
modelBuilder.Entity<Product>()
    .HasOne<Category>()
    .WithMany()
    .HasForeignKey(x => x.CategoryId);

modelBuilder.Entity<OrderItem>()
    .HasOne<Order>()
    .WithMany()
    .HasForeignKey(x => x.OrderId);

modelBuilder.Entity<OrderItem>()
    .HasOne<Product>()
    .WithMany()
    .HasForeignKey(x => x.ProductId);
    }
}