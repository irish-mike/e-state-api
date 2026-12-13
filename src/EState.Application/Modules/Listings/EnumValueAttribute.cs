using System.ComponentModel.DataAnnotations;
using EState.Application.Common;

namespace EState.Application.Modules.Listings;

[AttributeUsage(AttributeTargets.Property)]
public abstract class EnumValueAttribute : ValidationAttribute
{
	public abstract IReadOnlyCollection<string> Names { get; }
}

internal sealed class EnumValueAttribute<TEnum> : EnumValueAttribute
	where TEnum : struct, Enum
{
	public override IReadOnlyCollection<string> Names => EnumUtils.GetSnakeCaseNames<TEnum>();

	public override bool IsValid(object? value)
	{
		if (value is null)
			return true;

		return value is string name && EnumUtils.IsDefined<TEnum>(name);
	}
}
