
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace ScriptTaskExecutor.Engine.DataTypes
{
    /// <summary>
    /// Provides type conversion, serialization, and compatibility checking between <see cref="DataTypesEnum"/> values and .NET types.
    /// </summary>
    /// <remarks>
    /// To support new types:
    /// 1. Add to <see cref="DataTypesEnum"/>
    /// 2. Register with <see cref="RegisterType"/> before use (register it at program.cs preferably) 
    /// 3. Use the helper methods for serialization/deserialization
    /// </remarks>
    public static class DataTypeHelper
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
        };

        private static readonly ConcurrentDictionary<DataTypesEnum, Type> _typeMappings = new()
        {
            [DataTypesEnum.Byte] = typeof(byte),
            [DataTypesEnum.Int16] = typeof(short),
            [DataTypesEnum.Int32] = typeof(int),
            [DataTypesEnum.Int64] = typeof(long),
            [DataTypesEnum.Float] = typeof(float),
            [DataTypesEnum.Double] = typeof(double),
            [DataTypesEnum.Decimal] = typeof(decimal),
            [DataTypesEnum.Datetime] = typeof(DateTime),
            [DataTypesEnum.Datetimeoffset] = typeof(DateTimeOffset),
            [DataTypesEnum.Guid] = typeof(Guid),
            [DataTypesEnum.String] = typeof(string),
            [DataTypesEnum.Boolean] = typeof(bool),
            [DataTypesEnum.List] = typeof(List<>),
            [DataTypesEnum.Dictionary] = typeof(Dictionary<,>),
            [DataTypesEnum.Object] = typeof(object),
            [DataTypesEnum.Dynamic] = typeof(object)
        };

        private static readonly ConcurrentDictionary<DataTypesEnum, Func<object, string?>> _serializers = new()
        {
            [DataTypesEnum.List] = value => JsonSerializer.Serialize(value, _jsonOptions),
            [DataTypesEnum.Dictionary] = value => JsonSerializer.Serialize(value, _jsonOptions),
            [DataTypesEnum.Object] = value => JsonSerializer.Serialize(value, _jsonOptions),
            [DataTypesEnum.Dynamic] = value => JsonSerializer.Serialize(value, _jsonOptions),
            [DataTypesEnum.Datetime] = value => JsonSerializer.Serialize((DateTime)value),
            [DataTypesEnum.Datetimeoffset] = value => JsonSerializer.Serialize((DateTimeOffset)value),
            [DataTypesEnum.Float] = value => ((float)value).ToString(CultureInfo.InvariantCulture),
            [DataTypesEnum.Double] = value => ((double)value).ToString(CultureInfo.InvariantCulture),
            [DataTypesEnum.Decimal] = value => ((decimal)value).ToString(CultureInfo.InvariantCulture),
            [DataTypesEnum.Guid] = value => value.ToString(),
            [DataTypesEnum.String] = value => value.ToString(),
            [DataTypesEnum.Boolean] = value => value.ToString(),
            [DataTypesEnum.Byte] = value => value.ToString(),
            [DataTypesEnum.Int16] = value => value.ToString(),
            [DataTypesEnum.Int32] = value => value.ToString(),
            [DataTypesEnum.Int64] = value => value.ToString()
        };

        private static readonly ConcurrentDictionary<DataTypesEnum, Func<string, object?>> _deserializers = new()
        {
            [DataTypesEnum.Byte] = value => byte.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Int16] = value => short.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Int32] = value => int.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Int64] = value => long.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Float] = value => float.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Double] = value => double.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Decimal] = value => decimal.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Datetime] = value => DateTime.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Datetimeoffset] = value => DateTimeOffset.Parse(value, CultureInfo.InvariantCulture),
            [DataTypesEnum.Guid] = value => Guid.Parse(value),
            [DataTypesEnum.String] = value => value,
            [DataTypesEnum.Boolean] = value => bool.Parse(value),
            [DataTypesEnum.List] = value => JsonSerializer.Deserialize<List<object>>(value),
            [DataTypesEnum.Dictionary] = value => JsonSerializer.Deserialize<Dictionary<string, object>>(value),
            [DataTypesEnum.Object] = value => JsonSerializer.Deserialize<object>(value),
            [DataTypesEnum.Dynamic] = ParseDynamicValue
        };

        /// <summary>
        /// Registers a new data type with its system type and conversion handlers
        /// </summary>
        /// <param name="dataType">Enum value to register</param>
        /// <param name="systemType">The actual .NET type</param>
        /// <param name="serializer">Function to serialize the type to string</param>
        /// <param name="deserializer">Function to deserialize from string</param>
        /// <exception cref="ArgumentNullException">Thrown if any parameter is null</exception>
        /// <example>
        /// <code>
        /// DataTypeHelper.RegisterType(
        ///     DataTypesEnum.TimeOnly,
        ///     typeof(TimeOnly),
        ///     value => ((TimeOnly)value).ToString("O"),
        ///     value => TimeOnly.Parse(value));
        /// </code>
        /// </example>
        public static void RegisterType(DataTypesEnum dataType, Type systemType,
            Func<object, string> serializer, Func<string, object> deserializer)
        {
            _typeMappings[dataType] = systemType;
            _serializers[dataType] = serializer;
            _deserializers[dataType] = deserializer;
        }

        /// <summary>
        /// Gets the .NET system type for a registered <see cref="DataTypesEnum"/>
        /// </summary>
        /// <param name="dataType">Enum value to lookup</param>
        /// <returns>The corresponding system type</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if type not registered</exception>
        public static Type GetSystemType(DataTypesEnum dataType)
        {
            if (_typeMappings.TryGetValue(dataType, out var type))
            {
                return type;
            }
            throw new ArgumentOutOfRangeException(nameof(dataType), $"Unsupported data type: {dataType}");
        }

        /// <summary>
        /// Serializes a value to string based on its registered type.
        /// </summary>
        /// <param name="type">The data type enum.</param>
        /// <param name="value">Value to serialize (null returns null).</param>
        /// <returns>Serialized string representation.</returns>
        /// <exception cref="NotSupportedException">Thrown if type not registered.</exception>
        public static string? SerializeValue(DataTypesEnum type, object? value)
        {
            if (value == null)
                return null;

            if (_serializers.TryGetValue(type, out var serializer))
            {
                return serializer(value);
            }
            throw new NotSupportedException($"Serialization not supported for type: {type}");
        }

        /// <summary>
        /// Converts a string to an object of the specified type.
        /// </summary>
        /// <param name="value">String to deserialize (null returns null).</param>
        /// <param name="dataType">Target data type.</param>
        /// <returns>Deserialized object.</returns>
        /// <exception cref="NotSupportedException">Thrown if type not registered.</exception>
        public static object? ConvertToType(string? value, DataTypesEnum dataType)
        {
            if (value == null)
                return null;

            if (_deserializers.TryGetValue(dataType, out var deserializer))
            {
                return deserializer(value);
            }
            throw new NotSupportedException($"Unsupported data type: {dataType}");
        }

        /// <summary>
        /// Checks if a value is compatible with an expected type
        /// </summary>
        /// <param name="expectedType">The type to check against</param>
        /// <param name="value">Value to check (null checks for nullable compatibility)</param>
        /// <returns>True if compatible, false otherwise</returns>
        /// <remarks>
        /// Handles numeric conversions, nullable types, collections and dictionaries
        /// </remarks>
        public static bool IsCompatibleType(Type expectedType, object value)
        {
            if (value == null)
                return !expectedType.IsValueType || Nullable.GetUnderlyingType(expectedType) != null;

            Type valueType = value.GetType();

            // Handle direct type assignment
            if (expectedType.IsAssignableFrom(valueType))
                return true;

            // Handle numeric type compatibility (widening or safe range-checked narrowing)
            if (IsAllowedNumericConversion(valueType, expectedType) ||
                IsSafeNumericConversion(value, valueType, expectedType))
            {
                return true;
            }

            // Handle nullable types
            Type? underlyingExpectedType = Nullable.GetUnderlyingType(expectedType);
            if (underlyingExpectedType != null)
            {
                return IsCompatibleType(underlyingExpectedType, value);
            }

            // Handle common collection interfaces: IEnumerable<T>, List<T>, ICollection<T>, IList<T>
            // and recursively validate elements
            if (expectedType.IsGenericType)
            {
                Type? enumerableInterface = expectedType
                        .GetInterfaces()
                        .FirstOrDefault(i => i.IsGenericType &&
                                             (i.GetGenericTypeDefinition() == typeof(IEnumerable<>) ||
                                              i.GetGenericTypeDefinition() == typeof(List<>) ||
                                              i.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                                              i.GetGenericTypeDefinition() == typeof(IList<>))
                                        );

                if (enumerableInterface != null)
                {
                    Type elementType = enumerableInterface.GetGenericArguments()[0];
                    if (value is System.Collections.IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (!IsCompatibleType(elementType.BaseType ?? elementType, item))
                                return false;
                        }
                        return true;
                    }
                }
            }
            
            // Handle IDictionary<TKey, TValue>
            if (expectedType.IsGenericType &&
                expectedType.GetGenericTypeDefinition() == typeof(IDictionary<,>))
            {
                Type[] dictTypes = expectedType.GetGenericArguments();
                if (value is System.Collections.IDictionary dict)
                {
                    foreach (var key in dict.Keys)
                    {
                        if (!IsCompatibleType(dictTypes[0], key))
                            return false;
                    }
                    foreach (var val in dict.Values)
                    {
                        if (!IsCompatibleType(dictTypes[1], val))
                            return false;
                    }
                    return true;
                }
            }
            return false;
        }

        private static bool IsNumericType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;

            return type == typeof(int) || type == typeof(double) || type == typeof(decimal) ||
                   type == typeof(long) || type == typeof(short) || type == typeof(float) ||
                   type == typeof(byte) || type == typeof(ulong) || type == typeof(ushort) ||
                   type == typeof(uint) || type == typeof(sbyte);
        }

        private static bool IsAllowedNumericConversion(Type from, Type to)
        {
            from = Nullable.GetUnderlyingType(from) ?? from;
            to = Nullable.GetUnderlyingType(to) ?? to;

            if (from == to)
                return true;

            // Widening numeric conversions allowed:
            if (from == typeof(byte))
                return to == typeof(short) || to == typeof(ushort) ||
                       to == typeof(int) || to == typeof(uint) ||
                       to == typeof(long) || to == typeof(ulong) ||
                       to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(short))
                return to == typeof(int) || to == typeof(long) ||
                       to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(ushort))
                return to == typeof(int) || to == typeof(uint) || to == typeof(long) || to == typeof(ulong) ||
                       to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(int))
                return to == typeof(long) ||
                       to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(uint))
                return to == typeof(long) || to == typeof(ulong) ||
                       to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(long))
                return to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(ulong))
                return to == typeof(float) || to == typeof(double) || to == typeof(decimal);

            if (from == typeof(float))
                return to == typeof(double);

            // No other widening conversions allowed
            return false;
        }

        /// <summary>
        /// Checks whether a numeric <paramref name="value"/> can be safely converted to <paramref name="targetType"/>
        /// without fractional data loss or numeric overflow.
        /// </summary>
        private static bool IsSafeNumericConversion(object value, Type valueType, Type targetType)
        {
            targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (!IsNumericType(valueType) || !IsNumericType(targetType))
                return false;

            // Reject fractional values when converting to integral target types.
            if (IsIntegralType(targetType))
            {
                switch (value)
                {
                    case double d when !double.IsFinite(d) || Math.Truncate(d) != d:
                    case float f when !float.IsFinite(f) || MathF.Truncate(f) != f:
                    case decimal m when decimal.Truncate(m) != m:
                        return false;
                }
            }

            if (targetType == typeof(float) && value is double dbl)
            {
                return !double.IsFinite(dbl) || (dbl >= float.MinValue && dbl <= float.MaxValue);
            }

            try
            {
                Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception ex) when (ex is OverflowException or InvalidCastException)
            {
                return false;
            }
        }

        private static bool IsIntegralType(Type type)
        {
            return type == typeof(byte) || type == typeof(sbyte) ||
                   type == typeof(short) || type == typeof(ushort) ||
                   type == typeof(int) || type == typeof(uint) ||
                   type == typeof(long) || type == typeof(ulong);
        }

        /// <summary>
        /// Parses a string input for <see cref="DataTypesEnum.Dynamic"/> as JSON when valid,
        /// falling back to the raw string literal for plain text inputs (such as MVC form values).
        /// </summary>
        private static object? ParseDynamicValue(string value)
        {
            try
            {
                return JsonSerializer.Deserialize<object>(value);
            }
            catch (JsonException)
            {
                return value;
            }
        }


    }

}
