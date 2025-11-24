using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Helpers
{
    /// <summary>
    /// Class with seperated logic for validations
    /// </summary>
    public class ValidationHepler
    {
        /// <summary>
        /// static method for validation of any kind of model
        /// </summary>
        /// <param name="obj">object of model that needs validation </param>
        /// <exception cref="ArgumentException">If Validation Fails, throws ArguemntException with first error message</exception>
        internal static void ModelValidation(object obj)
        {
            ValidationContext validationContext = new ValidationContext(obj);
            List<ValidationResult> validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(obj, validationContext, validationResults, true);

            if (!isValid)
            {
                throw new ArgumentException(validationResults.FirstOrDefault()?.ErrorMessage);
            }
        }
    }
}
