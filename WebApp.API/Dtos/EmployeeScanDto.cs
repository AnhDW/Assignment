using WebApp.API.Entities;

namespace WebApp.API.Dtos
{
    public class EmployeeScanDto
    {
        public long Id { get; set; }
        public string UserCode { get; set; }
        public int FromLineCode { get; set; }
        public int LineCode { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public DateTime Date { get; set; }
        public bool IsIn { get; set; } = false;
        public UserDto? User { get; set; }
    }
}
