namespace Fine.Models
{
    public class Fine
    {
        public int id { get; set; }
        public int CarId { get; set; }
        public double Amount { get; set; }
        public int ViolationId { get; set; }
        public DateTime Date { get; set; }
        public bool isPaid { get; set; }
    }
}
