using Microsoft.EntityFrameworkCore.Migrations;

namespace Lavash.Migrations
{
    public partial class NormalizeOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Orders
                (Id, OrderDate, CustomerId, EmployeeId,
                OrderTypeId, OrderStatusId, PaymentMethodId)

                SELECT r.OrderNo, datetime(r.OrderDate),
                    c.Id, e.Id, t.Id, s.Id, m.Id
                FROM RawOrders r
                JOIN Customers c ON c.Phone = r.Phone
                JOIN Employees e ON e.Name = r.EmployeeName
                JOIN OrderTypes t ON t.Name = r.OrderType
                JOIN OrderStatuses s ON s.Name = r.OrderStatus
                JOIN PaymentMethods m ON m.Name = r.PaymentMethod;

                INSERT INTO OrderItems
                (OrderId, ProductId, Quantity, UnitPrice)

                SELECT r.OrderNo, p.Id,
                    json_extract(j.value, '$[2]'),
                    json_extract(j.value, '$[3]')
                FROM RawOrders r
                CROSS JOIN json_each(r.Items) j
                JOIN Categories c
                    ON c.Name = json_extract(j.value, '$[0]')
                JOIN Products p
                    ON p.CategoryId = c.Id
                    AND p.Name = json_extract(j.value, '$[1]');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM OrderItems
                WHERE OrderId IN (SELECT OrderNo FROM RawOrders);

                DELETE FROM Orders
                WHERE Id IN (SELECT OrderNo FROM RawOrders);
            ");
        }
    }
}