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
        Console.WriteLine("Enter Customer ID: ");
        
        int id;
        
        bool wentThrough = false;

        while(wentThrough == false)
        {
        try
        {
            id = int.Parse(Console.ReadLine());
            wentThrough = true;
        }
        catch
        {
            Console.WriteLine("Detta är ett fel meddelande");
            
        }
        }

         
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