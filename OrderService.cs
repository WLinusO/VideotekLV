using System.Data.Common;

public class OrderService
{
    Order order = new();
    

    public readonly List<RentToOrder> rentToOrders = new();

    public void setCustomerId(int cId)
    {
        order.CustomerId = cId;
    }

    //Add PhysicalCopy to rent to order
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
        
        AddDataToOrder();

        //Skapa En Ny Order i databasen
        order.Id = SQL_Queries.CreateOrderInDB(order);
        if (order.Id == 0) throw new Exception("Order skapades inte");
        //Skapa RentToOrder i databasen

        foreach(RentToOrder rto in rentToOrders)
        {
            SQL_Queries.CreateRentToOrderInDB(rto, order);
        }

    }

    private void AddDataToOrder()
    {
        order.RentDate = DateOnly.FromDateTime(DateTime.Now);
        order.ReturnByDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7));
        
        int TotalPrice = CalculateTotalPrice();
        
        order.TotalPrice = TotalPrice;

    }

    public void PrintReceipt()
    {
        
        Console.WriteLine("--Kvitto--");

        showCurrentPhysicalCopiesScanned();

        Console.WriteLine("Total Pris: " + CalculateTotalPrice());
        Console.WriteLine("Sista inlämningsdag: " + order.ReturnByDate);
    }

    private int CalculateTotalPrice()
    {
        int TotalPrice = 0;
        foreach(RentToOrder rto in rentToOrders)
        {
            TotalPrice += rto.Price;
        }
        return TotalPrice;

    }

    
}

