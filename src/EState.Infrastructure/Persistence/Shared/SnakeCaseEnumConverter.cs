using EState.Application.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EState.Infrastructure.Persistence.Shared;

internal sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
	value => EnumUtils.ToSnakeCase(value),
	value => EnumUtils.ToEnum<TEnum>(value))
	where TEnum : struct, Enum;
