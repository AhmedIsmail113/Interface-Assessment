using Payroll.Domain.Common;

namespace Payroll.Domain.Entities
{
    public class EmployeeAllowance : ModifiableEntity
    {
        public const int NameMaxLength = 100;

        internal EmployeeAllowance(Guid creatorUserId,
                                   Guid employeeId,
                                   string name,
                                   decimal amount,
                                   DateOnly effectiveFrom,
                                   DateOnly? effectiveTo) : base(creatorUserId)
        {
            EmployeeId = employeeId;
            SetDetails(name, amount, effectiveFrom, effectiveTo);
        }

        private EmployeeAllowance()
        {
        }

        public Guid EmployeeId { get; private set; }
        public string Name { get; private set; } = null!;
        public decimal Amount { get; private set; }

        /// <summary>First month it applies, stored as the first day of that month.</summary>
        public DateOnly EffectiveFrom { get; private set; }

        /// <summary>Last month it applies (inclusive), or null while it is ongoing.</summary>
        public DateOnly? EffectiveTo { get; private set; }

        public bool IsEffectiveIn(DateOnly month)
        {
            DateOnly payslipMonth = FirstDayOfMonth(month);

            return !IsDeleted
                && EffectiveFrom <= payslipMonth
                && (EffectiveTo is null || EffectiveTo >= payslipMonth);
        }

        internal void Update(Guid userId, string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo)
        {
            SetDetails(name, amount, effectiveFrom, effectiveTo);
            MarkAsModified(userId);
        }

        internal void End(Guid userId, DateOnly lastMonth)
        {
            SetEffectivePeriod(EffectiveFrom, lastMonth);
            MarkAsModified(userId);
        }

        private void SetDetails(string name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo)
        {
            SetEffectivePeriod(effectiveFrom, effectiveTo);
            Name = name.Trim();
            Amount = amount;
        }

        private void SetEffectivePeriod(DateOnly effectiveFrom, DateOnly? effectiveTo)
        {
            DateOnly firstMonth = FirstDayOfMonth(effectiveFrom);
            DateOnly? lastMonth = effectiveTo is null ? null : FirstDayOfMonth(effectiveTo.Value);

            if (lastMonth < firstMonth)
            {
                throw new ArgumentException($"{nameof(EffectiveTo)} cannot be before {nameof(EffectiveFrom)}.", nameof(EffectiveTo));
            }

            EffectiveFrom = firstMonth;
            EffectiveTo = lastMonth;
        }

        private static DateOnly FirstDayOfMonth(DateOnly date) => new(date.Year, date.Month, 1);
    }
}
