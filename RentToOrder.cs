class RentToOrder
{
    int OrderId { get; set; }
    int PysicalOrderId { get; set; }
    DateOnly ExpectedReturnDate { get; set; }
    DateOnly? ActualReturnDate { get; set; }
    decimal Price { get; set; }
}