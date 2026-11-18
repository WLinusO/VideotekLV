public class Order
{
    public int Id { get; set; }
    public DateOnly RentDate { get; set; }
    public DateOnly ReturnByDate { get; set; }
    public int TotalPrice { get; set; }
    public int CustomerId { get; set; }
}