using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TeamProject.App.Customization
{
    internal class ValidationFailedResponseFactory
    {
        public static IActionResult Get(ActionContext actionContext)
        {
            var problems = CreateErrorDictionary(actionContext.ModelState);
            var response = new ValidationFailedResponseData(problems);

            return new BadRequestObjectResult(response);
        }

        private static Dictionary<string, string[]> CreateErrorDictionary(ModelStateDictionary modelState)
        {
            ArgumentNullException.ThrowIfNull(modelState);

            var errorDictionary = new Dictionary<string, string[]>(StringComparer.Ordinal);

            foreach (var keyModelStatePair in modelState)
            {
                var key = PropertyNameConverter.ToCamelCase(keyModelStatePair.Key);

                if (keyModelStatePair.Value.ValidationState == ModelValidationState.Invalid)
                {
                    var errors = keyModelStatePair.Value.Errors;

                    if ((errors is not null) && (0 < errors.Count))
                    {
                        if (errors.Count == 1)
                        {
                            var errorMessage = GetErrorMessage(errors[0]);
                            errorDictionary.Add(key, [errorMessage]);
                        }
                        else
                        {
                            var errorMessages = new string[errors.Count];
                            for (var i = 0; i < errors.Count; i++)
                            {
                                errorMessages[i] = GetErrorMessage(errors[i]);
                            }

                            errorDictionary.Add(key, errorMessages);
                        }
                    }
                }
            }

            return errorDictionary;
        }

        private static string GetErrorMessage(ModelError error)
        {
            return string.IsNullOrEmpty(error.ErrorMessage) ? "Invalid value" : error.ErrorMessage;
        }
    }
}
