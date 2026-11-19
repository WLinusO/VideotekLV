public class OrderService
{
    Order order = new();
    RentToOrder rentToOrder = new();



    public void setCustomerId(int cId)
    {
        order.CustomerId = cId;
    }

    //Add movie to rent to order
    public void AddMovieToRTO(string casseteBC)
    {
        //PhysicalCopy physicalCopy = SQL_Queries.GetPhysicalCopyInfoFomBarrcode(casseteBC);
    }
}