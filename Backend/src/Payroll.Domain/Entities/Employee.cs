using Payroll.Domain.Common;
using Payroll.Domain.Enums;

namespace Payroll.Domain.Entities
{
    public class Employee : ModifiableEntity
    {
        public const int FullNameMaxLength = 100;
        public const int EmailMaxLength = 256;
        public const int JobTitleMaxLength = 100;
        public const int DepartmentMaxLength = 100;

        private readonly List<EmployeeAllowance> allowances = [];
        private readonly List<EmployeeDeduction> deductions = [];

        public Employee(Guid creatorUserId,
                        string fullName,
                        string email,
                        string jobTitle,
                        string department,
                        DateOnly hireDate,
                        decimal baseMonthlySalary,
                        EmployeeStatus status = EmployeeStatus.Active) : base(creatorUserId)
        {
            SetDetails(fullName, email, jobTitle, department, hireDate, baseMonthlySalary, status);
        }

        private Employee()
        {
        }

        public string FullName { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string JobTitle { get; private set; } = null!;
        public string Department { get; private set; } = null!;
        public DateOnly HireDate { get; private set; }
        public decimal BaseMonthlySalary { get; private set; }
        public EmployeeStatus Status { get; private set; }

        public IEnumerable<EmployeeAllowance> Allowances => allowances.AsReadOnly();
        public IEnumerable<EmployeeDeduction> Deductions => deductions.AsReadOnly();

        public void Update(Guid userId,
                           string fullName,
                           string email,
                           string jobTitle,
                           string department,
                           DateOnly hireDate,
                           decimal baseMonthlySalary,
                           EmployeeStatus status)
        {
            SetDetails(fullName, email, jobTitle, department, hireDate, baseMonthlySalary, status);
            MarkAsModified(userId);
        }

        public EmployeeAllowance AddAllowance(Guid userId, string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo = null)
        {
            var allowance = new EmployeeAllowance(userId, Id, name, amount, effectiveFrom, effectiveTo);
            allowances.Add(allowance);
            return allowance;
        }

        public bool UpdateAllowance(Guid userId, Guid allowanceId, string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo)
        {
            EmployeeAllowance? allowance = FindAllowance(allowanceId);
            allowance?.Update(userId, name, amount, effectiveFrom, effectiveTo);
            return allowance is not null;
        }

        public bool EndAllowance(Guid userId, Guid allowanceId, DateOnly lastMonth)
        {
            EmployeeAllowance? allowance = FindAllowance(allowanceId);
            allowance?.End(userId, lastMonth);
            return allowance is not null;
        }

        public bool RemoveAllowance(Guid userId, Guid allowanceId)
            => FindAllowance(allowanceId)?.Delete(userId) ?? false;

        public EmployeeDeduction AddDeduction(Guid userId, string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo = null)
        {
            var deduction = new EmployeeDeduction(userId, Id, name, amount, effectiveFrom, effectiveTo);
            deductions.Add(deduction);
            return deduction;
        }

        public bool UpdateDeduction(Guid userId, Guid deductionId, string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo)
        {
            EmployeeDeduction? deduction = FindDeduction(deductionId);
            deduction?.Update(userId, name, amount, effectiveFrom, effectiveTo);
            return deduction is not null;
        }

        public bool EndDeduction(Guid userId, Guid deductionId, DateOnly lastMonth)
        {
            EmployeeDeduction? deduction = FindDeduction(deductionId);
            deduction?.End(userId, lastMonth);
            return deduction is not null;
        }

        public bool RemoveDeduction(Guid userId, Guid deductionId)
            => FindDeduction(deductionId)?.Delete(userId) ?? false;

        private void SetDetails(string fullName,
                                string email,
                                string jobTitle,
                                string department,
                                DateOnly hireDate,
                                decimal baseMonthlySalary,
                                EmployeeStatus status)
        {
            FullName = fullName.Trim();
            Email = email.Trim().ToLowerInvariant();
            JobTitle = jobTitle.Trim();
            Department = department.Trim();
            HireDate = hireDate;
            BaseMonthlySalary = baseMonthlySalary;
            Status = status;
        }

        private EmployeeAllowance? FindAllowance(Guid allowanceId)
            => allowances.FirstOrDefault(allowance => allowance.Id == allowanceId && !allowance.IsDeleted);

        private EmployeeDeduction? FindDeduction(Guid deductionId)
            => deductions.FirstOrDefault(deduction => deduction.Id == deductionId && !deduction.IsDeleted);
    }
}
