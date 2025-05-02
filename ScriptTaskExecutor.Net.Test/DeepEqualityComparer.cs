using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Collections;

namespace ScriptTaskExecutor.Net.Test
{
    public class DeepEqualityComparer : IEqualityComparer<object?>
    {
        public new bool Equals(object? x, object? y)
        {
            if (x == null || y == null)
                return x == y;

            if (ReferenceEquals(x, y))
                return true;

            if (IsSimple(x.GetType()) && IsSimple(y.GetType()))
                return x.Equals(y);

            // Compare dictionaries
            if (x is IDictionary<string, object?> dictX && y is IDictionary<string, object?> dictY)
            {
                if (dictX.Count != dictY.Count)
                    return false;

                foreach (var kvp in dictX)
                {
                    if (!dictY.TryGetValue(kvp.Key, out var valY))
                        return false;

                    if (!Equals(kvp.Value, valY))
                        return false;
                }

                return true;
            }

            // Compare enumerables
            if (x is IEnumerable enumerableX && y is IEnumerable enumerableY)
            {
                return EnumerablesEqual(enumerableX, enumerableY);
            }

            // Compare complex objects
            var typeX = x.GetType();
            if (typeX != y.GetType())
                return false;

            foreach (var prop in typeX.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var valX = prop.GetValue(x);
                var valY = prop.GetValue(y);
                if (!Equals(valX, valY))
                    return false;
            }

            foreach (var field in typeX.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                var valX = field.GetValue(x);
                var valY = field.GetValue(y);
                if (!Equals(valX, valY))
                    return false;
            }

            return true;
        }

        private bool EnumerablesEqual(IEnumerable x, IEnumerable y)
        {
            var enumeratorX = x.GetEnumerator();
            var enumeratorY = y.GetEnumerator();

            while (true)
            {
                bool movedX = enumeratorX.MoveNext();
                bool movedY = enumeratorY.MoveNext();

                if (movedX != movedY)
                    return false;

                if (!movedX)
                    break;

                if (!Equals(enumeratorX.Current, enumeratorY.Current))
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