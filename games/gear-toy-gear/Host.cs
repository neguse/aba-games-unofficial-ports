using Lub;
using Lubx;

// 音と、残す記録。ゲームは Send で頼む。
static class FrameHost
{
    // 番号は、効果音が Sound.names の順で、その後が BGM。
    static readonly List<string> musicNames = ["Gtg1", "Gtg2", "Gtg3"];
    public static readonly Dictionary<int, FrameSoundLoop> loops = [];
    // save/ は lub のユーザーのデータの置き場所。web は読み終わるまで Pending なので、読めるまで Begin で試し、それまでは保存しない。
    public const string savePath = "save/gear-toy-gear/scores.txt";
    public static bool loaded = false;
    static int music = -1;
    static float musicVolume = 1;
    static bool audioStarted = false;

    public static bool Available() => true;
    public static void Load()
    {
        // 起動してからの時間は毎回違うので、起動ごとに違う流れになる (--fixed-dt なら毎回 0 で、同じ流れになる)。
        Game.frame.Seed(Bits.OfFloat(Sys.Seconds()));
    }
    static SoundRef? Clip(int index)
    {
        string name = index < Sound.names.Count ? Sound.names[index] : musicNames[index - Sound.names.Count];
        return Assets.Wav(name, $"audio/{name}.wav");
    }
    public static void Begin()
    {
        if (!loaded)
        {
            var scoresFile = Io.LoadText(savePath);
            if (scoresFile.Status != IoStatus.Pending)
            {
                loaded = true;
                if (scoresFile.Text is { } scores) Game.frame.LoadScores(scores);
            }
        }
        // 鳴らさない frame も宣言し続けて、読んだ音を残す。
        for (int i = 0; i < Sound.names.Count + musicNames.Count; i++)
        {
            if (Clip(i) is { } clip && !audioStarted)
            {
                Audio.Play(clip, volume: 0);
                audioStarted = true;
            }
        }
    }
    public static void End(bool focused)
    {
        if (!focused) return;
        if (music >= 0 && Clip(music) is { } track) Audio.Voice("music", track, volume: musicVolume, loop: true);
        foreach (var (id, loop) in loops.Pairs())
            if (Clip(loop.Sound) is { } clip) Audio.Voice($"cue{id}", clip, pan: loop.Pan, loop: true);
    }
    static float Pan(List<string> parts, int start)
    {
        float x = parts[start].ToFloatOrNull() ?? 0;
        float z = parts[start + 2].ToFloatOrNull() ?? 0;
        return x / Math.Max(1, Math.Sqrt(x * x + z * z));
    }
    public static void Send(string topic, string payload)
    {
        switch (topic)
        {
            case "scores.save":
                if (loaded) _ = Io.SaveText(savePath, payload);
                break;
            case "music.loop": music = Sound.names.Count + (payload.ToIntOrNull() ?? 0); musicVolume = 1; break;
            case "music.stop": music = -1; break;
            case "music.volume": musicVolume = payload.ToFloatOrNull() ?? 0; break;
            case "sound.play":
                if (Clip(payload.ToIntOrNull() ?? 0) is { } sound) Audio.Play(sound);
                break;
            case "spatial.play":
                var parts = payload.SplitBy(",");
                int id = parts[0].ToIntOrNull() ?? 0;
                int index = parts[1].ToIntOrNull() ?? 0;
                float pan = Pan(parts, 3);
                if (parts[2] == "1") loops[id] = new FrameSoundLoop { Sound = index, Pan = pan };
                else if (Clip(index) is { } clip) Audio.Play(clip, pan: pan);
                break;
            case "spatial.update":
                var update = payload.SplitBy(",");
                int key = update[0].ToIntOrNull() ?? 0;
                if (loops.GetOrNull(key) is { } loop) loop.Pan = Pan(update, 1);
                break;
            case "spatial.stop": loops.Remove(payload.ToIntOrNull() ?? 0); break;
            default: break;
        }
    }
}

class FrameSoundLoop { public required int Sound; public required float Pan; }
