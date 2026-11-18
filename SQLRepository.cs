using System.Data.Common;
using Dapper;

public static class SQL_Queries
{
    public static Customer GetCustomer()
    {




        return new();

    }


    public static List<Customer> GetAllCustomers()
    {
        using var db = Database.Create();
        var customers = db.Query<Customer>("SELECT * FROM Customer").ToList();
        return customers;
    }

}


