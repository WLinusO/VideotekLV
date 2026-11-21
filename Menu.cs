using System.Reflection;

public static class Menu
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

        string input = "";

        while (input != "0")
        {

            Console.Clear();
            bool IDwentThrough = false;

            //CHECKNING AV KUND ID
            while (IDwentThrough == false)
            {

                Console.WriteLine("0. Avbryt");
                Console.WriteLine("Ange Kund ID: ");
                try
                {
                    input = Console.ReadLine();
                    if (input == "0") return;

                    int customerId = int.Parse(input);
                    IDwentThrough = SQL_Queries.isIdValid(customerId);

                    if (IDwentThrough == true)
                    {

                        oS.setCustomerId(customerId);
                        Customer customer = SQL_Queries.GetCustomer(customerId);
                        Console.WriteLine($"Kund id giltlig: {customer.Name} - {customer.PhoneNumber}");

                    }

                }
                catch
                {
                    Console.WriteLine("Detta är ett fel meddelande");

                }

            }

            input = "";
            string cassetteBarcode;

            // "SCANNA" IN FILMER MED STRECKKOD
            while (input != "1")
            {

                bool BarcodeIsValid;
                Console.WriteLine("1. Färdigt scannat");
                Console.WriteLine("0. Avbryt");
                Console.WriteLine("Ange Kassett Streckkod: ");

                try
                {

                    input = Console.ReadLine();
                    if (input == "0") return;
                    cassetteBarcode = input;

                    // ALLA STRECKKODER BÖRJAR MED "VT-"
                    if (!cassetteBarcode.Contains("VT-")) throw new InvalidDataException();



                    BarcodeIsValid = SQL_Queries.BarcodeIsValid(cassetteBarcode);

                    if (!BarcodeIsValid)
                    {
                        Console.WriteLine("Ogiltlig streckod");
                    }
                    else if (BarcodeIsValid)
                    {

                        Movies film = SQL_Queries.GetMovieInfoFromBarcode(cassetteBarcode);
                        Console.WriteLine($"Filmen '{film.Name}' har blivit tillagd");

                        oS.AddPhysicalCopyToRTO(cassetteBarcode);
                    }


                }
                catch (InvalidDataException)
                {
                    Console.WriteLine("Inkorrekt streckkods format. Scanna igen");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Något gick fel. Scanna igen");
                    Console.WriteLine(ex.StackTrace);
                }

            }

            input = "";
            //VISAR TOTALA ORDERN
            while (input != "1")
            {
                Console.Clear();
                Console.WriteLine("1. Slut gör order");
                Console.WriteLine("0. Avbryt");
                Console.WriteLine("--Order total--");

                //Skriv ut alla in scannade filmer

                oS.showCurrentPhysicalCopiesScanned();


                Console.WriteLine("Ange val: ");
                if (input == "0") return;
                input = Console.ReadLine();

            }
            // FÄRDIG GÖR ORDER
            input = "";
            while (input != "1")
            {

                Console.WriteLine("1. Konfirmera");
                Console.WriteLine("0. Avbryt");
                Console.WriteLine("Är du säker?: ");
                input = Console.ReadLine();

                if (input == "1")
                {
                    oS.FinishOrder();
                    Console.WriteLine("Order färdig");
                    oS.PrintReceipt();
                }


            }



        }

    }

    public static void ReturnMovie()
    {
        Console.Clear();
        Console.WriteLine("---- Lämna tillbaka film ----");

        while (true)
        {
            Console.WriteLine("0. Klar");
            Console.WriteLine("Ange Kassett Streckkod: ");
            string barcode = Console.ReadLine();
            if (barcode == "0") return;

            if (!barcode.Contains("VT-") || !SQL_Queries.BarcodeIsValid(barcode))
            {
                Console.WriteLine("Ogiltlig streckkod");
                continue;
            }

            RentToOrder rental = SQL_Queries.GetActiveRentalFromBarcode(barcode);
            if (rental == null)
            {
                Console.WriteLine("Den här kassetten är inte uthyrd");
                continue;
            }

            SQL_Queries.ReturnRental(rental);

            Movies film = SQL_Queries.GetMovieInfoFromBarcode(barcode);
            Console.WriteLine($"'{film.Name}' har lämnats tillbaka");

            int daysLate = DateOnly.FromDateTime(DateTime.Now).DayNumber - rental.ExpectedReturnDate.DayNumber;
            if (daysLate > 0)
                Console.WriteLine($"OBS: Filmen är {daysLate} dagar sen!");
        }
    }
    public static void ShowLateMovies()
    {

        DBCheck.ShowAllLateMovies();

    }
    public static void ShowCustomers()
    {
        Console.Clear();
        Console.WriteLine("---- Kunder ----");

        List<Customer> customers = SQL_Queries.GetAllCustomers();
        foreach (var customer in customers)
        {
            Console.WriteLine($" {customer.Id} - {customer.Name} - {customer.Address} - {customer.PhoneNumber}");
        }
    }
    public static void AddCustomer()
    {
        Console.Clear();
        Console.WriteLine("---- Lägg till kund ----");

        Console.WriteLine("Name: ");
        string name = Console.ReadLine();
        Console.WriteLine("Adress: ");
        string address = Console.ReadLine();
        Console.WriteLine("Phonenumber: ");
        string phoneNumber = Console.ReadLine();

        Customer customer = new Customer();
        customer.Name = name;
        customer.Address = address;
        customer.PhoneNumber = phoneNumber;
        int newId = SQL_Queries.AddCustomer(customer);

        Console.WriteLine($"Kunden {name} har lagts till med ID: {newId}");

    }
    public static void ShowMovies()
    {

        List<Movies> movies = SQL_Queries.GetAllMovies();
        foreach (var movie in movies)
        {
            Console.WriteLine($"{movie.Name} - {movie.ReleaseDate} - {movie.RentPrice} Kr");
        }

    }

    public static void RemoveMovie()
    {
        Console.Clear();
        Console.WriteLine("---- Ta bort film ----");

        List<Movies> movies = SQL_Queries.GetAllMovies();
        foreach (var m in movies)
        {
            Console.WriteLine($"{m.Id}. {m.Name} - {m.ReleaseDate}");
        }

        Console.WriteLine("0. Avbryt");
        Console.WriteLine("Ange film ID: ");

        if (!int.TryParse(Console.ReadLine(), out int movieId))
        {
            Console.WriteLine("Ogiltligt ID");
            return;
        }
        if (movieId == 0) return;

        Movies movie = SQL_Queries.GetMovie(movieId);
        if (movie == null)
        {
            Console.WriteLine("Det finns ingen film med det ID:t");
            return;
        }

        if (SQL_Queries.MovieHasRentals(movieId))
        {
            Console.WriteLine($"'{movie.Name}' har uthyrningshistorik och kan inte tas bort.");
            return;
        }

        Console.WriteLine($"Är du säker på att du vill ta bort '{movie.Name}' och alla dess kassetter? (j/n)");
        if (Console.ReadLine()?.Trim().ToLower() != "j")
        {
            Console.WriteLine("Avbrutet");
            return;
        }

        SQL_Queries.DeleteMovie(movieId);
        Console.WriteLine($"Filmen '{movie.Name}' har tagits bort");
    }
}