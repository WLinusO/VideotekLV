using System.Data.Common;
using Dapper;

public static class SQL_Queries
{
    public static Customer GetCustomer(int id)
    {
        using var db = Database.Create();
        var customer = db.QueryFirst<Customer>(
           "SELECT * FROM Customer WHERE Id = @Id",
            new { Id = id }
        );


        return customer;

    }

    public static int AddCustomer(Customer customer)
    {
        using var db = Database.Create();

        int newId = db.ExecuteScalar<int>(
            "INSERT INTO Customer (Name, Address, PhoneNumber) " +

            "VALUES (@Name, @Address, @PhoneNumber); " +

            "SELECT LAST_INSERT_ID();", customer


        );
        return newId;
    }

    public static List<Movies> GetAllMovies()
    {
        using var db = Database.Create();
        var movies = db.Query<Movies>("SELECT * FROM Movies").ToList();
        return movies;
    }


    public static List<Customer> GetAllCustomers()
    {
        using var db = Database.Create();
        var customers = db.Query<Customer>("SELECT * FROM Customer").ToList();
        return customers;
    }

    public static bool isIdValid(int customerID)
    {
        bool isValid = false;

        using var db = Database.Create();
        isValid = db.ExecuteScalar<bool>("SELECT EXISTS (SELECT 1 FROM Customer WHERE id = @CustomerId)",
         new { CustomerId = customerID });


        return isValid;
    }

    public static bool BarcodeIsValid(string cassetteBarcode)
    {
        bool isValid = false;

        using var db = Database.Create();
        isValid = db.ExecuteScalar<bool>("SELECT EXISTS (SELECT 1 FROM PhysicalCopy WHERE Barcode = @CassetteBarcode)",
        new { CassetteBarcode = cassetteBarcode });

        return isValid;
    }

    public static Movies GetMovieInfoFromBarcode(string cassetteBarcode)
    {
        using var db = Database.Create();
        Movies movie = db.Query<Movies>(
        "SELECT Movies.Name, Movies.ReleaseDate, Movies.RentPrice, Movies.IsNew, Movies.id " +
        "FROM Movies JOIN PhysicalCopy ON Movies.id = PhysicalCopy.MovieId " +
        "WHERE PhysicalCopy.Barcode = @barcode", new { barcode = cassetteBarcode }).FirstOrDefault();
        return movie;
    }

    public static PhysicalCopy GetPhysicalCopyInfoFromBarcode(string cassetteBarcode)
    {
        using var db = Database.Create();

        PhysicalCopy physicalCopy = db.Query<PhysicalCopy>("Select PhysicalCopy.Id, PhysicalCopy.MovieId, PhysicalCopy.Barcode " +
        "From PhysicalCopy " +
        "where PhysicalCopy.Barcode = @barcode", new { barcode = cassetteBarcode }).FirstOrDefault();

        return physicalCopy;

    }

    public static PhysicalCopy GetPhysicalCopyInfoFromID(int id)
    {
        using var db = Database.Create();

        PhysicalCopy physicalCopy = db.Query<PhysicalCopy>("Select PhysicalCopy.Id, PhysicalCopy.MovieId, PhysicalCopy.Barcode " +
        "From PhysicalCopy " +
        "where PhysicalCopy.Id = @Id", new { Id = id }).FirstOrDefault();

        return physicalCopy;
    }

    public static int CreateOrderInDB(Order order)
    {
        using var db = Database.Create();

        var newId = db.ExecuteScalar<int>(
            "INSERT INTO `Order` (RentDate, ReturnByDate, TotalPrice, CustomerId) " +
            "VALUES (@RentDate, @ReturnByDate, @TotalPrice, @CustomerId); " +
            "SELECT LAST_INSERT_ID();",
            new { order.RentDate, order.ReturnByDate, order.TotalPrice, order.CustomerId });

        return newId;
    }

    public static void CreateRentToOrderInDB(RentToOrder rto, Order order)
    {
        using var db = Database.Create();


        db.Execute(
            "insert into RentToOrder(OrderId, PhysicalCopyId, ExpectedReturnDate, Price )" +
            "values(@OrderId, @PhysicalCopyId, @ExpectedReturnDate, @Price)"
            , new { OrderId = order.Id, PhysicalCopyId = rto.PhysicalCassetteId, ExpectedReturnDate = rto.ExpectedReturnDate, Price = rto.Price });
    }

    public static Movies GetMovie(int movieId)
    {
        using var db = Database.Create();
        return db.QueryFirstOrDefault<Movies>(
            "SELECT * FROM Movies WHERE id = @Id", new { Id = movieId });
    }

    // Har någon kassett av filmen någonsin hyrts ut?
    public static bool MovieHasRentals(int movieId)
    {
        using var db = Database.Create();
        return db.ExecuteScalar<bool>(
            "SELECT EXISTS (SELECT 1 FROM RentToOrder " +
            "JOIN PhysicalCopy ON PhysicalCopy.Id = RentToOrder.PhysicalCopyId " +
            "WHERE PhysicalCopy.MovieId = @MovieId)",
            new { MovieId = movieId });
    }

    // Tar bort filmens kassetter och sedan filmen, allt eller inget
    public static void DeleteMovie(int movieId)
    {
        using var db = Database.Create();
        db.Open();
        using var transaction = db.BeginTransaction();

        db.Execute("DELETE FROM PhysicalCopy WHERE MovieId = @MovieId",
            new { MovieId = movieId }, transaction);
        db.Execute("DELETE FROM Movies WHERE id = @MovieId",
            new { MovieId = movieId }, transaction);

        transaction.Commit();
    }


    public static List<LateMovie> GetLateMovies()
    {
        using var db = Database.Create();
        return db.Query<LateMovie>(
            "SELECT Movies.Name AS MovieName, " +
            "       RentToOrder.ExpectedReturnDate, " +
            "       DATEDIFF(CURDATE(), RentToOrder.ExpectedReturnDate) AS DaysLate, " +
            "       Customer.Name AS CustomerName, " +
            "       Customer.PhoneNumber " +
            "FROM RentToOrder " +
            "JOIN PhysicalCopy ON RentToOrder.PhysicalCopyId = PhysicalCopy.Id " +
            "JOIN Movies       ON PhysicalCopy.MovieId = Movies.Id " +
            "JOIN `Order`      ON RentToOrder.OrderId = `Order`.Id " +
            "JOIN Customer     ON `Order`.CustomerId = Customer.Id " +
            "WHERE RentToOrder.ActualReturnDate IS NULL " +
            "  AND RentToOrder.ExpectedReturnDate < CURDATE()"
        ).ToList();
    }

    public static RentToOrder GetActiveRentalFromBarcode(string barcode)
    {
        using var db = Database.Create();
        return db.QueryFirstOrDefault<RentToOrder>(
            "SELECT RentToOrder.OrderId, RentToOrder.PhysicalCopyId AS PhysicalCassetteId, " +
            "       RentToOrder.ExpectedReturnDate, RentToOrder.Price " +
            "FROM RentToOrder " +
            "JOIN PhysicalCopy ON RentToOrder.PhysicalCopyId = PhysicalCopy.Id " +
            "WHERE PhysicalCopy.Barcode = @Barcode AND RentToOrder.ActualReturnDate IS NULL",
            new { Barcode = barcode });
    }

    public static void ReturnRental(RentToOrder rto)
    {
        using var db = Database.Create();
        db.Execute(
            "UPDATE RentToOrder SET ActualReturnDate = CURDATE() " +
            "WHERE OrderId = @OrderId AND PhysicalCopyId = @PhysicalCopyId AND ActualReturnDate IS NULL",
            new { rto.OrderId, PhysicalCopyId = rto.PhysicalCassetteId });
    }


}


