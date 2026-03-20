namespace ASP_PractTest_1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string Customer { get; set; }
    }
}
