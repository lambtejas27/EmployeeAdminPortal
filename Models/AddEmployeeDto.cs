namespace EmployeeAdminPortal.Models
{
    public class AddEmployeeDto
    {
        public required String Name { get; set; }
        public required String Email { get; set; }
        public String? Phone { get; set; }

        public Decimal Salary { get; set; }
    }
}
