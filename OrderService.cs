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
        Console.Clear();
        //SKRIVER UT ALLA INSCANNADE PHYSICAL COPIES
        
        foreach(var scan in rentToOrders)
        {
            PhysicalCopy physicalCopy = SQL_Queries.GetPhysicalCopyInfoFromID(scan.PhysicalCassetteId);
            Movies movie = SQL_Queries.GetMovieInfoFromBarcode(physicalCopy.Barcode);

            Console.WriteLine($"{movie.Name} - {movie.RentPrice} kr");
        }
        
    }

    public void FinishOrder()
    {
        //Skapa En Ny Order i databasen
        //Skapa RentToOrder i databasen

    }

    
}

