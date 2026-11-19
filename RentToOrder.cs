public class RentToOrder
{
    public int OrderId { get; set; }
    public int PhysicalCassetteId { get; set; }
    public DateOnly ExpectedReturnDate { get; set; }
    public DateOnly? ActualReturnDate { get; set; }
    public int Price { get; set; }
}