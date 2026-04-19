namespace WebApp.API.Entities
{
    public class EmployeeScan
    {
        public long Id { get; set; }
        public string UserCode { get; set; }
        public int LineCode { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public DateTime Date { get; set; }

        public ApplicationUser User { get; set; }
    }
}
