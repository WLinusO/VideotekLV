while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== VIDEOTEKET =====");
    Console.WriteLine("1. Hyr ut film");
    Console.WriteLine("2. Lämna tillbaka film");
    Console.WriteLine("3. Visa försenade filmer");
    Console.WriteLine("4. Visa kunder");
    Console.WriteLine("5. Lägg till kund");
    Console.WriteLine("6. Visa filmer");
    Console.WriteLine("7. Lägg till film");
    Console.WriteLine("8. Lägg till kassett");
    Console.WriteLine("9. Gör film gammal");
    Console.WriteLine("10. Ta bort kassett");
    Console.WriteLine("11. Ta bort film");
    Console.WriteLine("12. Visa kassetter");
    Console.WriteLine("0. Avsluta");

    int choice = menu.ReadNumber("Välj: ");

    if (choice == 0)
    {
        break;
    }

    // Om något går fel (t.ex. en regel bryts) skriver vi ut felet i stället för att krascha
    try
    {
        switch (choice)
        {
            case 1: menu.RentMovie(); break;
            case 2: menu.ReturnMovie(); break;
            case 3: menu.ShowLateMovies(); break;
            case 4: menu.ShowCustomers(); break;
            case 5: menu.AddCustomer(); break;
            case 6: menu.ShowMovies(); break;
            case 7: menu.AddMovie(); break;
            case 8: menu.AddCassette(); break;
            case 9: menu.MakeMovieOld(); break;
            case 10: menu.RemoveCassette(); break;
            case 11: menu.RemoveMovie(); break;
            case 12: menu.ShowCassettes(); break;
            default: Console.WriteLine("Det valet finns inte."); break;
        }
    }
    catch (Exception e)
    {
        Console.WriteLine("Fel: " + e.Message);
    }
}