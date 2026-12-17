using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lavash.Migrations
{
    public partial class AddRawOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE TABLE RawOrders (
                    OrderNo INTEGER PRIMARY KEY,
                    OrderDate TEXT,
                    CustomerName TEXT,
                    Phone TEXT,
                    EmployeeName TEXT,
                    OrderType TEXT,
                    PaymentMethod TEXT,
                    OrderStatus TEXT,
                    Items TEXT,
                    Total INTEGER
                );

                INSERT INTO RawOrders VALUES
                (101, '2026-12-15', 'Анна', '+70000000001', 'Илья',
                'С собой', 'Карта', 'Выдан',
                '[[""Шаурма"",""Шаурма классическая"",2,260],[""Напитки"",""Морс"",1,90]]', 610),

                (102, '2026-12-15', 'Максим', '+70000000002', 'Илья',
                'В зале', 'Наличные', 'Выдан',
                '[[""Шаурма"",""Шаурма сырная"",1,290],[""Закуски"",""Картофель фри"",1,140]]', 430),

                (103, '2026-12-15', 'Олег', '+70000000003', 'Вера',
                'С собой', 'Карта', 'Выдан',
                '[[""Шаурма"",""Шаурма острая"",1,280]]', 280),

                (104, '2026-12-16', 'Анна', '+70000000001', 'Вера',
                'В зале', 'Карта', 'Выдан',
                '[[""Шаурма"",""Шаурма сырная"",1,290],[""Напитки"",""Морс"",1,90]]', 380),

                (105, '2026-12-16', 'Олег', '+70000000003', 'Илья',
                'С собой', 'Наличные', 'Отменён',
                '[[""Шаурма"",""Шаурма классическая"",1,260]]', 260),

                (106, '2026-12-16', 'Мария', '+70000000004', 'Вера',
                'В зале', 'Карта', 'Готовится',
                '[[""Шаурма"",""Шаурма овощная"",1,220],[""Напитки"",""Чай"",2,60]]', 340);
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE RawOrders;");
        }
    }
}