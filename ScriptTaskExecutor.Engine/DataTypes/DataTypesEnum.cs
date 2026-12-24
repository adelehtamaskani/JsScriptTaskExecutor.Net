namespace ScriptTaskExecutor.Engine.DataTypes
{
    /// <summary>
    /// Supported variable data types for marshaling values between .NET and the JavaScript engine.
    /// </summary>
    public enum DataTypesEnum
    {
        /// <summary>8-bit unsigned integer (<see cref="byte"/>).</summary>
        Byte,
        /// <summary>16-bit signed integer (<see cref="short"/>).</summary>
        Int16,
        /// <summary>32-bit signed integer (<see cref="int"/>).</summary>
        Int32,
        /// <summary>64-bit signed integer (<see cref="long"/>).</summary>
        Int64,
        /// <summary>Single-precision floating-point number (<see cref="float"/>).</summary>
        Float,
        /// <summary>Double-precision floating-point number (<see cref="double"/>).</summary>
        Double,
        /// <summary>High-precision decimal number (<see cref="decimal"/>).</summary>
        Decimal,
        /// <summary>Date and time value (<see cref="DateTime"/>).</summary>
        Datetime,
        /// <summary>Date and time with UTC offset (<see cref="DateTimeOffset"/>).</summary>
        Datetimeoffset,
        /// <summary>Globally unique identifier (<see cref="System.Guid"/>).</summary>
        Guid,
        /// <summary>UTF-16 text string (<see cref="string"/>).</summary>
        String,
        /// <summary>Boolean true/false value (<see cref="bool"/>).</summary>
        Boolean,
        /// <summary>Ordered collection mapped to a JavaScript array (<see cref="List{T}"/>).</summary>
        List,
        /// <summary>Key-value map mapped to a JavaScript object (<see cref="Dictionary{TKey, TValue}"/>).</summary>
        Dictionary,
        /// <summary>
        /// Arbitrary structured object: serializes non-null inputs via <c>JSON.parse</c> and converts JavaScript objects
        /// to <see cref="System.Dynamic.ExpandoObject"/> on output.
        /// </summary>
        Object,
        /// <summary>
        /// Schema-less dynamic value: passes primitives directly and complex values via <c>JSON.parse</c> on input,
        /// and auto-converts JavaScript outputs without strict type checks (<see cref="List{Object}"/> for arrays,
        /// <see cref="Dictionary{String, Object}"/> for objects, or native primitives).
        /// </summary>
        Dynamic,
    }
}
