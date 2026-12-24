static class MmArrays
{
    public static List<T> Make<T>(int n, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var a = [];
        for (int i = 0; i < n; i++)
            a[i] = create();
        return a;
    }
}
