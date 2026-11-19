using System.Reflection;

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
        
        OrderService oS = new();
        

        int customerId;
        
        bool IDwentThrough = false;

        while(IDwentThrough == false)
        {
        Console.Clear();    
        Console.WriteLine("Ange Kund ID: ");
        try
        {
            customerId = int.Parse(Console.ReadLine());
            
            IDwentThrough = SQL_Queries.isIdValid(customerId);

            if(IDwentThrough == true)
                {
                    
                    oS.setCustomerId(customerId);

                    Console.WriteLine("IdWentThrough är nu true (1) // Debug Meddelande");
                    
                }

        }
        catch
        {
            Console.WriteLine("Detta är ett fel meddelande");
                
        }

        }

        bool ScanningDone = false;
        

        while(ScanningDone == false)
        {
            
            bool BarcodeIsValid = false;
            Console.WriteLine("Ange Kassett Streckkod: ");

            try
            {
                
                string cassetteBarcode = Console.ReadLine();

                if(!cassetteBarcode.Contains("VT")) throw new Exception();

                BarcodeIsValid = SQL_Queries.BarcodeIsValid(cassetteBarcode);

                Movies film = SQL_Queries.GetMovieInfoFromBarcode(cassetteBarcode);
                


                if(BarcodeIsValid == true)
                {
               

                    Console.WriteLine($"Filmen '{film.Name}' har blivit tillagd");
                    oS.AddMovieToRTO(cassetteBarcode);
                }
                else if(!BarcodeIsValid)
                {
                    Console.WriteLine("Filmen fanns inte");
                }
               

            }
            catch(Exception)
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