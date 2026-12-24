
using Microsoft.ClearScript;
using ScriptTaskExecutor.Engine.DataTypes;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;

namespace ScriptTaskExecutor.Engine.Executors
{
    /// <summary>
    /// Provides utility methods to convert ClearScript <see cref="ScriptObject"/> instances
    /// into native .NET types such as <see cref="List{T}"/>, <see cref="Dictionary{TKey,TValue}"/>,
    /// and primitive types for safe usage after the script engine is disposed.
    /// </summary>
    public static class ScriptResultConverter
    {
        /// <summary>
        /// Recursively converts a JavaScript object returned by ClearScript into a .NET-native structure.
        /// </summary>
        /// <param name="value">The object to convert. Can be a <see cref="ScriptObject"/>, array, dictionary, or primitive.</param>
        /// <param name="dataType">The expected data type.(default is null as unKnown type)</param>
        /// <returns>
        /// A native .NET representation:
        /// <list type="bullet">
        /// <item><description>JavaScript arrays are converted to <see cref="List{Object}"/>.</description></item>
        /// <item><description>JavaScript objects are converted to <see cref="Dictionary{String, Object}"/>.</description></item>
        /// <item><description>Primitive values (string, number, bool, etc.) are returned directly.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method is useful when you need to persist, compare, or inspect values returned
        /// from JavaScript after the V8 engine has been disposed.
        /// </remarks>
        public static object? ToNativeObject(object? value, DataTypesEnum? dataType = null)
        {
            if (value == null)
                return null;

            if (value is ScriptObject scriptObj)
            {
                bool treatAsArray = dataType == DataTypesEnum.List ||
                                (dataType == null && IsArray(scriptObj));

                if (treatAsArray)
                {
                    var list = new List<object?>();
                    foreach (var item in (IEnumerable)scriptObj)
                    {
                        list.Add(ToNativeObject(item));
                    }
                    return list;
                }

                // if type is object
                if(dataType == DataTypesEnum.Object)
                {
                    dynamic expando = new ExpandoObject();
                    var dict = (IDictionary<string, object?>)expando;

                    foreach (var prop in scriptObj.PropertyNames)
                    {
                        dict[prop] = ToNativeObject(scriptObj.GetProperty(prop));
                    }

                    return expando;
                }
                else
                {
                    // is type is dictionary or other
                    var dict = new Dictionary<string, object?>();
                    foreach (var prop in scriptObj.PropertyNames)
                    {
                        dict[prop] = ToNativeObject(scriptObj.GetProperty(prop));
                    }
                    return dict;
                }

                
            }

            if (dataType.HasValue)
            {
                var targetType = DataTypeHelper.GetSystemType(dataType.Value);
                if (targetType != null && targetType != value.GetType() &&
                    targetType != typeof(object) && !targetType.IsGenericType)
                {
                    try
                    {
                        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
                    }
                    catch
                    {
                        // Fall back to the original value if conversion is not applicable.
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// Determines whether a given <see cref="ScriptObject"/> represents a JavaScript array.
        /// </summary>
        /// <param name="obj">The script object to inspect.</param>
        /// <returns><c>true</c> if the object has a numeric <c>length</c> property; otherwise, <c>false</c>.</returns>
        private static bool IsArray(ScriptObject obj)
        {
            try
            {
                var length = obj.GetProperty("length");
                return length is int;
            }
            catch
            {
                return false;
            }
        }
    }

}
