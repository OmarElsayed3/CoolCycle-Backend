using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CoolCycle_Backend.Infrastructure.Converters;

public class EnumConverter<TEnum>() : ValueConverter<TEnum, string>(v => v.ToString(), str => Enum.Parse<TEnum>(str))
    where TEnum : struct;
