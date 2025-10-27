using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Presentation.Validators
{
    public class YearRangeAttribute:ValidationAttribute
    {
        public int MinYear { get; }
        public YearRangeAttribute(int minYear)
        {
            this.MinYear = minYear;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value is int year)
            {
                int currentYear = DateTime.UtcNow.Year;

                if(year < MinYear ||  year > currentYear)
                {
                    return new ValidationResult($"Год публикации должен быть между {MinYear} и {currentYear}.");
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Неверный формат года публикации");
        }
    }
}
