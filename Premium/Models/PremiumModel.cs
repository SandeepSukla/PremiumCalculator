using System.ComponentModel.DataAnnotations;

namespace Premium.Models
{
    public class PremiumModel
    {
        public string   name { get; set; }
        public double   age  { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime dob  { get; set; }
        public string usual_occupation { get; set; }
        public double death_sum_insured { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (dob > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Date of birth cannot be in the future.",
                    new[] { nameof(dob) });
            }
           
            var minDob = DateTime.Today.AddYears(-120);
            if (dob < minDob)
            {
                yield return new ValidationResult(
                    "Date of birth is unreasonably old.",
                    new[] { nameof(dob) });
            }
        }

    }
}
