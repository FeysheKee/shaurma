namespace Lavash.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int OrderTypeId { get; set; }
    public int OrderStatusId { get; set; }
    public int PaymentMethodId { get; set; }
}