using System.Text.Json;

namespace EState.Application.Common;

public static class EnumUtils
{
	public static string ToSnakeCase<TEnum>(TEnum value) where TEnum : struct, Enum =>
		JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());

	/// <summary>Converts an exact lowercase snake-case name to its enum value.</summary>
	public static TEnum ToEnum<TEnum>(string name) where TEnum : struct, Enum
	{
		if (Lookup<TEnum>.ValuesByName.TryGetValue(name, out var value))
			return value;

		throw new ArgumentException($"Expected a snake-case {typeof(TEnum).Name} name.", nameof(name));
	}

	/// <summary>Returns null for null input. Otherwise the name must match lowercase snake case exactly.</summary>
	public static TEnum? ToNullableEnum<TEnum>(string? name) where TEnum : struct, Enum =>
		name is null ? null : ToEnum<TEnum>(name);

	public static IReadOnlyCollection<string> GetSnakeCaseNames<TEnum>() where TEnum : struct, Enum =>
		Lookup<TEnum>.ValuesByName.Keys;

	/// <summary>Checks for an exact match against the enum's lowercase snake-case names.</summary>
	public static bool IsDefined<TEnum>(string name) where TEnum : struct, Enum =>
		Lookup<TEnum>.ValuesByName.ContainsKey(name);

	private static class Lookup<TEnum> where TEnum : struct, Enum
	{
		public static readonly Dictionary<string, TEnum> ValuesByName = Enum.GetValues<TEnum>()
			.ToDictionary(ToSnakeCase, StringComparer.Ordinal);
	}
}
