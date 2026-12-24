static class WkArrays {
    public static List<T> Make<T>(int n, Func<T> create) {
        List<T> a = [];
        for (int i = 0; i < n; i++) a.Add(create());
        return a;
    }
}
