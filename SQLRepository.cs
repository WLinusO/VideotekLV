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
        isValid = db.ExecuteScalar<bool>( "SELECT EXISTS (SELECT 1 FROM Customer WHERE id = @CustomerId)",
         new { CustomerId = customerID });
        

        return isValid;
    }



}


