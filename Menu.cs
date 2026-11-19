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
        
        while(Console.ReadLine() != "0")
        {
        int customerId;
        
        bool IDwentThrough = false;

        //CHECKNING AV KUND ID
        while(IDwentThrough == false)
        {
        Console.Clear();
        Console.WriteLine("0. Avbryt");    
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

     
        
        // "SCANNA" IN FILMER MED STRECKKOD
        while(Console.ReadLine() != "1")
        {
            
            bool BarcodeIsValid;
            Console.WriteLine("1. Färdigt scannat");
            Console.WriteLine("0. Avbryt");
            Console.WriteLine("Ange Kassett Streckkod: ");

            try
            {
                
                string cassetteBarcode = Console.ReadLine();

                // ALLA STRECKKODER BÖRJAR MED "VT-"
                if(!cassetteBarcode.Contains("VT-")) throw new Exception();


                
                BarcodeIsValid = SQL_Queries.BarcodeIsValid(cassetteBarcode);
                
                if(!BarcodeIsValid)
                {
                    Console.WriteLine("Ogiltlig streckod");
                }
                else if(BarcodeIsValid)
                {
                       
                    Movies film = SQL_Queries.GetMovieInfoFromBarcode(cassetteBarcode);
                    Console.WriteLine($"Filmen '{film.Name}' har blivit tillagd");
                    
                    oS.AddPhysicalCopyToRTO(cassetteBarcode);
                }
               

            }
            catch(Exception)
            {   
                Console.WriteLine("Något gick fel, scanna streckkoden igen");
            }
            
        }

        //VISAR TOTALA ORDERN
        while(Console.ReadLine() != "1")
        {
            Console.WriteLine("1. Färdigt scannat");
            Console.WriteLine("0. Avbryt");
            Console.WriteLine("--Order total--");

            //Skriv ut alla in scannade filmer

            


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