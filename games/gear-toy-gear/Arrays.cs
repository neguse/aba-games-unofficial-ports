static class GtgArrays
{
    public static List<int> CopyInts(List<int> a)
    {
        List<int> b = Make(a.Count, () => 0);
        for (int i = 0; i < a.Count; i++)
            b[i] = a[i];
        return b;
    }

    public static List<T> Make<T>(int n, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var a = [];
        for (int i = 0; i < n; i++)
            a[(i)] = create();
        return a;
    }
}
