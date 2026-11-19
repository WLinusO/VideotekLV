public static class menu
{

    public static int ReadNumber(string UIText)
    {
        Console.WriteLine(UIText);

        int val;
        return val = int.Parse(Console.ReadLine());

     
    }


    public static void RentMovie()
    {
        
        
        // NY ORDER
        Order order = new();
        //
        // NY RentToOrder
        RentToOrder rentToOrder = new();

        int customerId;
        
        bool IDwentThrough = false;

        while(IDwentThrough == false)
        {
        Console.WriteLine("Ange Kund ID: ");
        try
        {
            customerId = int.Parse(Console.ReadLine());
            
            IDwentThrough = SQL_Queries.isIdValid(customerId);

            if(IDwentThrough == true)
                {
                    
                    order.CustomerId = customerId;
                    Console.WriteLine("IdWentThrough är nu true (1)");
                    
                }
            Console.WriteLine("IdWentThrough är nu true (2)");

        }
        catch
        {
            Console.WriteLine("Detta är ett fel meddelande");
                
        }

        }
        
        Console.WriteLine("IdWentThrough är nu true (3)");

         
    }

    public static void ReturnMovie()
    {}
    public static void ShowLateMovies()
    {}
    public static void ShowCustomers()
    {}
    public static void AddCustomer()
    {}
    public static void ShowMovies()
    {}
    public static void AddMovie()
    {}
    public static void AddCassette()
    {}
    public static void RemoveMovie()
    {}
}