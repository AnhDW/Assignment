namespace WebApp.API.Dtos
{
    public class ImportEmployeeScansDto
    {
        public DateTime ScanDate { get; set; }
        public IFormFile ScanFile { get; set; }
    }
}
