using Payroll.Domain.Entities;
using Payroll.Domain.Enums;

namespace Payroll.Infrastructure.Seeding
{
    internal static class SeedEmployees
    {
        public const string SaraEmail = "sara.ali@example.com";
        public const string OmarEmail = "omar.hassan@example.com";

        public static IReadOnlyList<Employee> Create(Guid creatorUserId)
        {
            Employee sara = NewEmployee("Sara Ali", SaraEmail, "Software Engineer", "Engineering", new DateOnly(2023, 3, 1), 12000m);
            sara.AddAllowance(creatorUserId, "Housing", 2000m, new DateOnly(2023, 3, 1));
            sara.AddAllowance(creatorUserId, "Transport", 500m, new DateOnly(2023, 3, 1));
            sara.AddDeduction(creatorUserId, "Loan", 750m, new DateOnly(2026, 3, 1), new DateOnly(2026, 8, 1));

            Employee omar = NewEmployee("Omar Hassan", OmarEmail, "Engineering Manager", "Engineering", new DateOnly(2020, 9, 15), 28000m);
            omar.AddAllowance(creatorUserId, "Housing", 5000m, new DateOnly(2020, 9, 1), new DateOnly(2025, 12, 1));
            omar.AddAllowance(creatorUserId, "Housing", 6000m, new DateOnly(2026, 1, 1));
            omar.AddDeduction(creatorUserId, "Equipment damage", 300m, new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 1));

            Employee mona = NewEmployee("Mona Khaled", "mona.khaled@example.com", "HR Specialist", "Human Resources", new DateOnly(2022, 1, 10), 9500.50m);
            mona.AddAllowance(creatorUserId, "Transport", 400m, new DateOnly(2022, 1, 1));

            return
            [
                sara,
                omar,
                mona,
                NewEmployee("Youssef Adel", "youssef.adel@example.com", "Junior Developer", "Engineering", new DateOnly(2025, 7, 1), 5000m),
                NewEmployee("Nour Ibrahim", "nour.ibrahim@example.com", "QA Engineer", "Engineering", new DateOnly(2024, 2, 18), 8200m),
                NewEmployee("Karim Mostafa", "karim.mostafa@example.com", "Accountant", "Finance", new DateOnly(2021, 5, 3), 10000m),
                NewEmployee("Laila Samir", "laila.samir@example.com", "Finance Manager", "Finance", new DateOnly(2019, 11, 1), 24500.75m),
                NewEmployee("Hassan Farouk", "hassan.farouk@example.com", "Sales Representative", "Sales", new DateOnly(2024, 6, 9), 6500m),
                NewEmployee("Dina Mahmoud", "dina.mahmoud@example.com", "Sales Manager", "Sales", new DateOnly(2020, 2, 2), 18000m),
                NewEmployee("Tarek Nabil", "tarek.nabil@example.com", "Support Agent", "Support", new DateOnly(2025, 10, 12), 4300m),
                NewEmployee("Salma Fathy", "salma.fathy@example.com", "Support Lead", "Support", new DateOnly(2022, 8, 21), 9000m),
                NewEmployee("Ali Reda", "ali.reda@example.com", "Marketing Specialist", "Marketing", new DateOnly(2021, 4, 4), 7800m, EmployeeStatus.Inactive)
            ];

            Employee NewEmployee(string fullName, string email, string jobTitle, string department, DateOnly hireDate, decimal salary, EmployeeStatus status = EmployeeStatus.Active)
                => new(creatorUserId, fullName, email, jobTitle, department, hireDate, salary, status);
        }
    }
}
