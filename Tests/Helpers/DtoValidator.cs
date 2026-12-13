using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Tests.Helpers;

/// <summary>
/// Validates a positional record the way ASP.NET Core model binding does: the data annotations
/// sit on the constructor parameters, which <see cref="Validator.TryValidateObject"/> does not read.
/// </summary>
public static class DtoValidator
{
    public static IReadOnlyList<string> InvalidMembers(object dto)
    {
        Type type = dto.GetType();
        ConstructorInfo constructor = type.GetConstructors()
            .OrderByDescending(c => c.GetParameters().Length)
            .First();

        List<string> invalidMembers = [];
        foreach (ParameterInfo parameter in constructor.GetParameters())
        {
            object? value = type.GetProperty(parameter.Name!)!.GetValue(dto);
            ValidationContext context = new(dto) { MemberName = parameter.Name };

            bool isInvalid = parameter.GetCustomAttributes<ValidationAttribute>()
                .Any(attribute => attribute.GetValidationResult(value, context) != ValidationResult.Success);
            if (isInvalid)
                invalidMembers.Add(parameter.Name!);
        }
        return invalidMembers;
    }
}
