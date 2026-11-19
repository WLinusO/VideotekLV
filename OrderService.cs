public class OrderService
{
    Order order = new();
    

    public readonly List<RentToOrder> rentToOrders = new();

    public void setCustomerId(int cId)
    {
        order.CustomerId = cId;
    }

    //Add movie(PhysicalCopy) to rent to order
    public void AddPhysicalCopyToRTO(string casseteBC)
    {
        RentToOrder rentToOrder = new();
        PhysicalCopy physicalCopy = SQL_Queries.GetPhysicalCopyInfoFromBarcode(casseteBC);
        Movies movie = SQL_Queries.GetMovieInfoFromBarcode(casseteBC);
        rentToOrder.PhysicalCassetteId = physicalCopy.Id;
        rentToOrder.ExpectedReturnDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7));
        rentToOrder.Price = movie.RentPrice;
        rentToOrders.Add(rentToOrder);
    }
    public void showCurrentPhysicalCopiesScanned()
    {

        
        
    }
}