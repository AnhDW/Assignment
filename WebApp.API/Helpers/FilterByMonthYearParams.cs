namespace WebApp.API.Helpers
{
    public class FilterByMonthYearParams
    {
        public int Month { get; set; } = DateTime.Now.Month;
        public int Year { get; set; } = DateTime.Now.Year;
    }
}
