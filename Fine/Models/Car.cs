namespace Fine.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public DateOnly Year { get; set; }
        public string OwnerName { get; set; }
        public int PassengerCount { get; set; }
        public string Passport { get; set; }
        public string Fuel { get; set; }
        public double Point { get; set; }
    }
}
