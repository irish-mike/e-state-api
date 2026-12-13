using System.Text.Json;

namespace EState.Infrastructure.Shared.Utils;

internal static class SharedUtils
{
	public static string ToSnakeCase<TEnum>(TEnum value) where TEnum : struct, Enum =>
		ToSnakeCaseName(value.ToString());

	public static TEnum ParseSnakeCase<TEnum>(string name) where TEnum : struct, Enum
	{
		foreach (var enumName in Enum.GetNames<TEnum>())
		{
			if (ToSnakeCaseName(enumName) == name)
				return Enum.Parse<TEnum>(enumName);
		}

		throw new ArgumentException($"Expected a snake-case {typeof(TEnum).Name} name.", nameof(name));
	}

	public static string[] SnakeCaseEnumNames<TEnum>() where TEnum : struct, Enum =>
		Enum.GetNames<TEnum>()
			.Select(ToSnakeCaseName)
			.ToArray();

	private static string ToSnakeCaseName(string name) =>
		JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
}
