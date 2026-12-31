namespace Payroll.Infrastructure.Seeding
{
    public class SeedDataOptions
    {
        public const string SectionName = "SeedData";

        public bool Enabled { get; set; }
        public string HrPassword { get; set; } = string.Empty;
        public string EmployeePassword { get; set; } = string.Empty;
    }
}
