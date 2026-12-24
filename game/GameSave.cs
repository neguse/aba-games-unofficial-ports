using Lub;

// ゲームの記録 (scores、replay) を save/<GameProfile.Id>/<名前>.txt に読み書きする。
// web の保存の場所は起動後に読み込みが終わるまで使えないので、Ready になるまで保存はしない。
static class GameSave
{
    static bool ready = false;

    static string Path(string name)
    {
        return $"save/{GameProfile.Id}/{name}.txt";
    }

    // 読み込みが終わったか (記録が無い場合も終わった扱い)。
    public static bool Ready(string name)
    {
        var status = Io.LoadText(Path(name)).Status;
        if (status != IoStatus.Pending)
            ready = true;
        return status != IoStatus.Pending;
    }

    // 記録の中身。無ければ (読み込み中も) null。
    public static string? Load(string name)
    {
        var text = Io.LoadText(Path(name)).Text;
        return text;
    }

    public static void Save(string name, string text)
    {
        if (ready)
            _ = Io.SaveText(Path(name), text);
    }
}
