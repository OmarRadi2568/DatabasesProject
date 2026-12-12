using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GCAIMP_UI.Services;

/// <summary>
/// Whole numbers from forms are plain decimal digits with an optional sign. The default binder also accepts
/// hexadecimal text such as "0x10" (read as 16), which no form should take as a quantity.
/// </summary>
public class StrictIntModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.ModelType;
        return type == typeof(int) || type == typeof(int?) ? new StrictIntModelBinder(type == typeof(int?)) : null;
    }
}

public class StrictIntModelBinder : IModelBinder
{
    private readonly bool _nullable;
    public StrictIntModelBinder(bool nullable) => _nullable = nullable;

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var result = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (result == ValueProviderResult.None) return Task.CompletedTask;
        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, result);

        string? raw = result.FirstValue;
        var messages = bindingContext.ModelMetadata.ModelBindingMessageProvider;
        string display = bindingContext.ModelMetadata.DisplayName ?? bindingContext.ModelMetadata.Name ?? bindingContext.ModelName;

        if (string.IsNullOrWhiteSpace(raw))
        {
            if (_nullable) { bindingContext.Result = ModelBindingResult.Success(null); return Task.CompletedTask; }
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, messages.ValueMustNotBeNullAccessor(display));
            return Task.CompletedTask;
        }

        if (int.TryParse(raw.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
            bindingContext.Result = ModelBindingResult.Success(value);
        else
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, messages.AttemptedValueIsInvalidAccessor(raw, display));
        return Task.CompletedTask;
    }
}
