using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EquityYouthApp.Services
{
    public class TrimmedStringModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext.ModelType != typeof(string))
            {
                return Task.CompletedTask;
            }

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

            string value = valueProviderResult.FirstValue ?? string.Empty;

            // Trim
            value = value.Trim();

            // Vérifie que le premier caractère n'est pas un chiffre
            if (!string.IsNullOrEmpty(value) && char.IsDigit(value[0]))
            {
                bindingContext.ModelState.AddModelError(bindingContext.ModelName, 
                    $"{bindingContext.ModelName} cannot start with a digit");
            }

            bindingContext.Result = ModelBindingResult.Success(value);
            return Task.CompletedTask;
        }
    }
}