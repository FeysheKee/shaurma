using Lavash;
using Microsoft.EntityFrameworkCore;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

using var context = new LavashContext();

Console.WriteLine("Количество записей в таблицах:");

Console.WriteLine($"Customers: {context.Customers.Count()}");
Console.WriteLine($"Employees: {context.Employees.Count()}");
Console.WriteLine($"Categories: {context.Categories.Count()}");
Console.WriteLine($"Products: {context.Products.Count()}");
Console.WriteLine($"Orders: {context.Orders.Count()}");
Console.WriteLine($"OrderItems: {context.OrderItems.Count()}");
Console.WriteLine($"PaymentMethods: {context.PaymentMethods.Count()}");
Console.WriteLine($"OrderStatuses: {context.OrderStatuses.Count()}");
Console.WriteLine($"OrderTypes: {context.OrderTypes.Count()}");

Console.WriteLine("\nПроверка переноса заказов:");

context.Database.OpenConnection();

using var command = context.Database.GetDbConnection().CreateCommand();

command.CommandText = @"
    SELECT r.OrderNo, r.Total,
        COALESCE(SUM(i.Quantity * i.UnitPrice), 0)
    FROM RawOrders r
    LEFT JOIN OrderItems i ON i.OrderId = r.OrderNo
    GROUP BY r.OrderNo, r.Total
    ORDER BY r.OrderNo;
";

using var reader = command.ExecuteReader();

while (reader.Read())
{
    int orderId = reader.GetInt32(0);
    int before = reader.GetInt32(1);
    int after = reader.GetInt32(2);

    Console.WriteLine($"Заказ {orderId}: было {before}, стало {after}");

    if (before == after)
        Console.WriteLine("Суммы совпадают");
    else
        Console.WriteLine("Ошибка переноса");
}