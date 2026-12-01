using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AnimalSanctuary.Models
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public FutureDateAttribute()
        {
            ErrorMessageResourceType = typeof(SharedResource);
            ErrorMessageResourceName = "Val_Req_Date_Future";
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is DateTime date)
            {
                return date.Date >= DateTime.Today;
            }

            if (value is string text)
            {
                return !DateTime.TryParse(text, out var parsed) || parsed.Date >= DateTime.Today;
            }

            return false;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var message = FormatErrorMessage(context.ModelMetadata.GetDisplayName() ?? string.Empty);

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-futuredate", message);
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}
