using System.Diagnostics.CodeAnalysis;

namespace ScriptTaskExecutor.Net.Test
{
    public class DictionaryComparer : IEqualityComparer<Dictionary<string, object?>>
    {
        private readonly DeepEqualityComparer _valueComparer = new();
        public bool Equals(Dictionary<string, object?>? x, Dictionary<string, object?>? y)
        {
            if (x == null || y == null)
                return x == y;

            if (x.Count != y.Count)
                return false;

            foreach (var kvp in x)
            {
                if (!y.TryGetValue(kvp.Key, out var yValue))
                    return false;

                if (!_valueComparer.Equals(kvp.Value, yValue))
                    return false;

            }

            return true;
        }

        public int GetHashCode([DisallowNull] Dictionary<string, object?> obj)
        {
            // For unit testing purposes, this can be simple and doesn't need to be performant
            int hash = 17;
            foreach (var kvp in obj)
            {
                hash = hash * 31 + (kvp.Key?.GetHashCode() ?? 0);
                hash = hash * 31 + (kvp.Value?.GetHashCode() ?? 0);
            }
            return hash;
        }
    }
}