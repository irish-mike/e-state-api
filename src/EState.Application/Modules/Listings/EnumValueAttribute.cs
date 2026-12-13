using System.ComponentModel.DataAnnotations;

namespace EState.Application.Modules.Listings;

[AttributeUsage(AttributeTargets.Property)]
public abstract class EnumValueAttribute : ValidationAttribute
{
	public abstract IReadOnlyCollection<string> Names { get; }
}

internal sealed class EnumValueAttribute<TEnum> : EnumValueAttribute
	where TEnum : struct, Enum
{
	public override IReadOnlyCollection<string> Names => SnakeCaseEnum<TEnum>.Names;

	public override bool IsValid(object? value)
	{
		if (value is null)
			return true;

		return value is string name && SnakeCaseEnum<TEnum>.IsDefined(name);
	}
}
