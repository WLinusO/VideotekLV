public static class DBCheck
{
   public static void ShowAllLateMovies()
   {
      var lateMovies = SQL_Queries.GetLateMovies();

      if (lateMovies.Count == 0)
      {
         Console.WriteLine("Inga försenade filmer.");
         return;
      }

      foreach (var m in lateMovies)
      {
         Console.WriteLine($"Film Namn: {m.MovieName} - Förväntat inlämnings dag {m.ExpectedReturnDate} - Dagar sen {m.DaysLate} | Kundnamn: {m.CustomerName} - Telefonnummer {m.PhoneNumber}");
      }
   }


}

public class LateMovie
{
   public string MovieName { get; set; }
   public DateOnly ExpectedReturnDate { get; set; }
   public int DaysLate { get; set; }
   public string CustomerName { get; set; }
   public string PhoneNumber { get; set; }
}