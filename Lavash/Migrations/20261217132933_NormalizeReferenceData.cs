using Microsoft.EntityFrameworkCore.Migrations;

namespace Lavash.Migrations
{
    public partial class NormalizeReferenceData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Customers (Name, Phone)
                SELECT DISTINCT CustomerName, Phone FROM RawOrders;

                INSERT INTO Employees (Name)
                SELECT DISTINCT EmployeeName FROM RawOrders;

                INSERT INTO OrderTypes (Name)
                SELECT DISTINCT OrderType FROM RawOrders;

                INSERT INTO OrderStatuses (Name)
                SELECT DISTINCT OrderStatus FROM RawOrders;

                INSERT INTO PaymentMethods (Name)
                SELECT DISTINCT PaymentMethod FROM RawOrders;

                INSERT INTO Categories (Name)
                SELECT DISTINCT json_extract(j.value, '$[0]')
                FROM RawOrders AS r, json_each(r.Items) AS j;

                INSERT INTO Products (CategoryId, Name, Price)
                SELECT DISTINCT c.Id,
                    json_extract(j.value, '$[1]'),
                    json_extract(j.value, '$[3]')
                FROM RawOrders AS r
                CROSS JOIN json_each(r.Items) AS j
                JOIN Categories AS c
                    ON c.Name = json_extract(j.value, '$[0]');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM Products;
                DELETE FROM Categories;
                DELETE FROM PaymentMethods;
                DELETE FROM OrderStatuses;
                DELETE FROM OrderTypes;
                DELETE FROM Employees;
                DELETE FROM Customers;
            ");
        }
    }
}