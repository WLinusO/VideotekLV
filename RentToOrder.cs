public class RentToOrder
{
    public int OrderId { get; set; }
    public int PysicalOrderId { get; set; }
    public DateOnly ExpectedReturnDate { get; set; }
    public DateOnly? ActualReturnDate { get; set; }
    public decimal Price { get; set; }
}