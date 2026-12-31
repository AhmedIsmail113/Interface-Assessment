namespace Payroll.Dtos.Common
{
    public class TaxBracket
    {
        /// <summary>The highest monthly income taxed at this rate. Empty for the last bracket, which has no limit.</summary>
        public decimal? UpTo { get; set; }

        /// <summary>A fraction, so 0.10 means 10%.</summary>
        public decimal Rate { get; set; }
    }
}
