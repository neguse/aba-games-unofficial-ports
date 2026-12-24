static class McdArrays
{
    public static List<T> Make<T>(int n, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var a = [];
        for (int i = 0; i < n; i++)
            a[i] = create();
        return a;
    }

    public static List<T> Append<T>(List<T> a, T value)
    {
        int n = a == null ? 0 : a.Count;
        // TODO(tcs): fill this list: every item needs a value
        var result = [];
        for (int i = 0; i < n; i++)
            result[i] = a[i];
        result[n] = value;
        return result;
    }
}
