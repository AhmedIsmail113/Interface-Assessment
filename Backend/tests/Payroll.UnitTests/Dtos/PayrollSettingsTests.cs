using Payroll.Dtos.Common;

namespace Payroll.UnitTests.Dtos
{
    public class PayrollSettingsTests
    {
        private readonly PayrollSettings settings = new()
        {
            TaxBrackets =
            [
                new TaxBracket { UpTo = 5000m, Rate = 0m },
                new TaxBracket { UpTo = 10000m, Rate = 0.10m },
                new TaxBracket { Rate = 0.20m }
            ],
            SocialInsuranceRate = 0.11m,
            SocialInsuranceCap = 10000m
        };

        [Fact]
        public void Complete_settings_are_valid() => Assert.True(settings.IsValid());

        [Fact]
        public void Insurance_cap_is_optional()
        {
            settings.SocialInsuranceCap = null;

            Assert.True(settings.IsValid());
        }

        [Fact]
        public void Tax_brackets_are_required()
        {
            settings.TaxBrackets = [];

            Assert.False(settings.IsValid());
        }

        [Fact]
        public void Last_bracket_cannot_have_a_limit()
        {
            settings.TaxBrackets[2].UpTo = 20000m;

            Assert.False(settings.IsValid());
        }

        [Fact]
        public void Only_the_last_bracket_can_have_no_limit()
        {
            settings.TaxBrackets[0].UpTo = null;

            Assert.False(settings.IsValid());
        }

        [Theory]
        [InlineData(5000)]
        [InlineData(4000)]
        public void Brackets_must_be_in_ascending_order(int secondLimit)
        {
            settings.TaxBrackets[1].UpTo = secondLimit;

            Assert.False(settings.IsValid());
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(10)]
        public void Rates_must_be_between_0_and_1(int rate)
        {
            settings.TaxBrackets[1].Rate = rate;
            Assert.False(settings.IsValid());

            settings.TaxBrackets[1].Rate = 0.10m;
            settings.SocialInsuranceRate = rate;
            Assert.False(settings.IsValid());
        }

        [Fact]
        public void Insurance_cap_must_be_above_zero()
        {
            settings.SocialInsuranceCap = 0m;

            Assert.False(settings.IsValid());
        }
    }
}
