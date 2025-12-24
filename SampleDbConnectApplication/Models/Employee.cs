namespace SampleDbConnectApplication.Models
{
    public class Employee
    {
        public int? Id { get; set; } = null;
        public string? Name { get; set; }
        public string? FirstName { get; set; }= string.Empty;

        public string? LastName { get; set; } = string.Empty;
    }
}
