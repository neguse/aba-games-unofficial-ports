using Lub;
using Lubx;

// 音と、残す記録。ゲームは Send で頼む。
static class FrameHost
{
    // 番号は、効果音が SoundManager.names の順で、その後が BGM。
    static readonly List<string> musicNames = ["tt1", "tt2", "tt3", "tt4"];
    // 効果音ごとの、原作の mixer の channel。同じ channel の音は、後の音が前の音を止める。
    static readonly List<int> channels = [0, 1, 1, 2, 3, 4, 4, 5, 6, 7];
    // channel ごとの、鳴らしている効果音。無ければ -1。
    static readonly List<int> playing = Lists.Repeat(-1, 8);
    static readonly List<string> soundKeys = Lists.Repeat("", 8);
    static int generation = 0;
    // save/ は lub のユーザーのデータの置き場所。web は読み終わるまで Pending なので、読めるまで Begin で試し、それまでは保存しない。
    const string saveRoot = "save/torus-trooper";
    static bool loaded = false;
    static int music = -1;
    static float fade = -1;
    static bool audioStarted = false;
    static string savedReplay = "";
    public static bool Available() => true;
    static void LoadSaves()
    {
        var manager = Game.manager;
        var scoresFile = Io.LoadText($"{saveRoot}/scores.txt");
        if (scoresFile.Status == IoStatus.Pending) return;
        loaded = true;
        if (scoresFile.Text is { } scores)
        {
            manager.prefManager.load(scores);
            manager.titleManager.start();
        }

        if (Io.LoadText($"{saveRoot}/replay.txt").Text is { } text)
        {
            var data = new ReplayData { };
            if (data.decode(text))
            {
                Game.savedReplay = text;
                savedReplay = text;
                manager.inGameState._replayData = data;
                manager.startTitle();
            }
        }
    }

    static void Save(string name, string text)
    {
        if (loaded) _ = Io.SaveText($"{saveRoot}/{name}.txt", text);
    }

    public static void SaveReplay()
    {
        if (Game.savedReplay == savedReplay) return;
        Save("replay", Game.savedReplay);
        savedReplay = Game.savedReplay;
    }

    static SoundRef? Clip(int index)
    {
        int count = SoundManager.names.Count;
        string name = index < count ? SoundManager.names[index] : musicNames[index - count];
        return Assets.Wav(name, $"audio/{name}.wav");
    }

    public static void Begin()
    {
        if (!loaded) LoadSaves();
        // 鳴らさない frame も宣言し続けて、読んだ音を残す。
        for (int i = 0; i < SoundManager.names.Count + musicNames.Count; i++)
        {
            if (Clip(i) is { } clip && !audioStarted)
            {
                Audio.Play(clip, volume: 0);
                audioStarted = true;
            }
        }
    }

    public static void End(bool focused, float dt)
    {
        SaveReplay();
        if (!focused) return;
        if (music >= 0 && Clip(music) is { } track)
        {
            Audio.Voice("music", track, volume: fade < 0 ? 1 : Math.Max(0, fade / 2), loop: true);
            if (fade >= 0)
            {
                fade -= dt;
                if (fade <= 0) music = -1;
            }
        }

        for (int channel = 0; channel < playing.Count; channel++)
        {
            int index = playing[channel];
            if (index >= 0 && Clip(index) is { } clip) Audio.Voice(soundKeys[channel], clip);
        }
    }

    public static void Send(string topic, string payload)
    {
        switch (topic)
        {
            case "scores.save": Save("scores", payload); break;
            case "music.loop": music = SoundManager.names.Count + (payload.ToIntOrNull() ?? 0); fade = -1; break;
            case "music.stop": music = -1; break;
            case "music.fade": fade = 2; break;
            case "sound.play":
                int index = payload.ToIntOrNull() ?? 0;
                playing[channels[index]] = index;
                soundKeys[channels[index]] = $"se{channels[index]}-{generation}";
                generation++;
                break;
            default: break;
        }
    }
}
