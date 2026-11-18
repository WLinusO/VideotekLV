public class Movies
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public int RentPrice { get; set; }
    public bool IsNew { get; set; }
}