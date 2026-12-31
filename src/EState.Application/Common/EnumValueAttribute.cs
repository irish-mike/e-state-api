using System.ComponentModel.DataAnnotations;

namespace EState.Application.Common;

[AttributeUsage(AttributeTargets.Property)]
public abstract class EnumValueAttribute : ValidationAttribute
{
	public abstract IReadOnlyCollection<string> Names { get; }

	public override bool IsValid(object? value) =>
		value switch
		{
			null => true,
			string name => Names.Contains(name),
			IEnumerable<string> names => names.All(Names.Contains),
			_ => false
		};
}

public sealed class EnumValueAttribute<TEnum> : EnumValueAttribute
	where TEnum : struct, Enum
{
	public override IReadOnlyCollection<string> Names => EnumUtils.GetSnakeCaseNames<TEnum>();
}

internal sealed class EnumNameAttribute<TEnum> : EnumValueAttribute
	where TEnum : struct, Enum
{
	public override IReadOnlyCollection<string> Names => Enum.GetNames<TEnum>();
}
