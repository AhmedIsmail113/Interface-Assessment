namespace Payroll.Dtos.Common
{
    public class PayrollSettings
    {
        public const string SectionName = "Payroll";

        /// <summary>Monthly tax brackets, from the lowest income to the highest.</summary>
        public List<TaxBracket> TaxBrackets { get; set; } = [];

        /// <summary>A fraction of the base salary, so 0.11 means 11%.</summary>
        public decimal SocialInsuranceRate { get; set; }

        /// <summary>The highest base salary that insurance is calculated on. Empty means no cap.</summary>
        public decimal? SocialInsuranceCap { get; set; }

        public bool IsValid()
            => HasValidTaxBrackets()
            && IsFraction(SocialInsuranceRate)
            && (SocialInsuranceCap is null or > 0);

        private bool HasValidTaxBrackets()
        {
            // The last bracket must have no limit, otherwise income above it would not be taxed.
            if (TaxBrackets.Count == 0 || TaxBrackets[^1].UpTo is not null)
            {
                return false;
            }

            decimal previousLimit = 0;
            foreach (TaxBracket bracket in TaxBrackets.SkipLast(1))
            {
                if (bracket.UpTo is null || bracket.UpTo <= previousLimit)
                {
                    return false;
                }

                previousLimit = bracket.UpTo.Value;
            }

            return TaxBrackets.All(bracket => IsFraction(bracket.Rate));
        }

        private static bool IsFraction(decimal rate) => rate is >= 0 and <= 1;
    }
}
