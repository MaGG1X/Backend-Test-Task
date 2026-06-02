namespace Backend.Models.Reports
{
    public class BirthdayOrdersReport
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }
    }
}