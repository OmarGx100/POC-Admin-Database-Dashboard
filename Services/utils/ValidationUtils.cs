using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.utils
{
    public class ValidationUtils
    {
        public static void ModelValidation(object obj)
        {
            ValidationContext context = new
                ValidationContext(obj);

            List<ValidationResult> validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(obj,
                context,
                validationResults,
                true);

            if (!isValid)
            {
                string errorMessages = string.Join("; ", validationResults.Select(vr => vr.ErrorMessage));
                throw new ArgumentException($"{nameof(obj)} validation failed: {errorMessages}");
            }
        }
    }
}
