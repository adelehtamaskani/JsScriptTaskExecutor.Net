using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace ScriptTaskExecutor.Net.Test
{
    public class DeepEqualityComparer : IEqualityComparer<object?>
    {
        public new bool Equals(object? x, object? y)
        {
            if (x == null || y == null)
                return x == y;

            if(ReferenceEquals(x, y)) 
                return true;

            if(x.GetType() != y.GetType()) 
                return false;

            // Compare dictionaries
            if (x is IDictionary<string, object?> dictX && y is IDictionary<string, object?> dictY)
            {
                if (dictX.Count != dictY.Count)
                    return false;

                foreach (var key in dictX.Keys)
                {
                    if (!dictY.TryGetValue(key, out var valY))
                        return false;

                    if (!Equals(dictX[key], valY))
                        return false;
                }

                return true;
            }

            // Compare lists or arrays
            if( x is IEnumerable<object?> listX && y is IEnumerable<object?> listY)
                return listX.SequenceEqual(listY);

            // Compare simple values
            if(IsSimple(x.GetType()))
                return x.Equals(y);

            // Compare complex objects (by public properties)
            var type = x.GetType();
            foreach( var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var valX = prop.GetValue(x);
                var valY = prop.GetValue(y);
                if(!Equals(valX, valY)) return false;
            }

            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                var valX = field.GetValue(x);
                var valY = field.GetValue(y);
                if(!Equals(valX, valY))
                    return false;
            }

            return true;
        }

        public int GetHashCode([DisallowNull] object? obj)
        {
            return obj?.GetHashCode() ?? 0;
        }

        private static bool IsSimple(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(Guid);
        }
    }
}