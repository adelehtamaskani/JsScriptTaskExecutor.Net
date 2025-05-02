using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Collections;
using System.Dynamic;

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
            if (x is IDictionary dictX && y is IDictionary dictY)
            {
                if (dictX.Count != dictY.Count)
                    return false;

                foreach (DictionaryEntry entry in dictX)
                {
                    if (!dictY.Contains(entry.Key))
                        return false;

                    var valY = dictY[entry.Key];
                    if (!Equals(entry.Value, valY))
                        return false;
                }

                return true;
            }

            // Compare enumerables
            if (x is IEnumerable enumerableX && y is IEnumerable enumerableY)
            {
                return EnumerablesEqual(enumerableX, enumerableY);
            }

            // Handle ExpandoObject and POCO comparison
            if (IsExpandoOrPoco(x) && IsExpandoOrPoco(y))
            {
                var dictx = ToPropertyDictionary(x);
                var dicty = ToPropertyDictionary(y);

                if (dictx.Count != dicty.Count)
                    return false;

                foreach (var kvp in dictx)
                {
                    if (!dicty.TryGetValue(kvp.Key, out var valY))
                        return false;

                    if (!Equals(kvp.Value, valY))
                        return false;
                }

                return true;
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

        private static bool IsExpandoOrPoco(object obj)
        {
            return obj is ExpandoObject || obj.GetType().IsClass && obj.GetType() != typeof(string);
        }

        private static Dictionary<string, object?> ToPropertyDictionary(object obj)
        {
            if (obj is ExpandoObject expando)
                return new Dictionary<string, object?>(expando);

            var dict = new Dictionary<string, object?>();
            var type = obj.GetType();
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                dict[prop.Name] = prop.GetValue(obj);
            }
            return dict;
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