using Lub;

static class FrameHost
{
    static readonly List<string> names = [Sound.names[0], Sound.names[1], Sound.names[2], Sound.names[3], Sound.names[4], Sound.names[5], Sound.names[6], Sound.names[7], "Gtg1", "Gtg2", "Gtg3"];
    static readonly List<int> sounds = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
    public static readonly Dictionary<int, FrameSoundLoop> loops = [];
    // save/ は lub のユーザーのデータの置き場所。web は読み終わるまで Pending なので、読めるまで Begin で試し、それまでは保存しない。
    const string savePath = "save/gear-toy-gear/scores.txt";
    static bool loaded = false;
    static int music = -1;
    static float musicVolume = 1;
    // TODO(tcs): VoiceOpts is gone: arguments take its place
    static readonly VoiceOpts voice = new VoiceOpts { Loop = true };
    // TODO(tcs): PlayOpts is gone: arguments take its place
    static readonly PlayOpts oneShot = new PlayOpts { };
    static bool audioStarted = false;

    public static bool Available() => true;
    public static void Load()
    {
        Game.frame.Seed(Random.Shared.Next());
    }
    public static void Begin()
    {
        if (!loaded)
        {
            var scoresFile = Io.LoadText(savePath);
            var scoresOrNull = scoresFile.Text;
            if (scoresFile.Status != IoStatus.Pending)
            {
                loaded = true;
                if (scoresOrNull is { } scores) Game.frame.LoadScores(scores);
            }
        }
        for (int i = 0; i < names.Count; i++)
        {
            // A sound whose declaration lapsed was released and returns null; decode it again.
            sounds[i] = Audio.KeepSound(names[i], 1) ?? 0;
            if (sounds[i] != 0) continue;
            var encodedFile = Io.LoadBytes($"audio/{names[i]}.wav");
            var error = encodedFile.Error;
            if (encodedFile.Status == IoStatus.Error) { // TODO(tcs): nothing shows that error is there
            Console.WriteLine(error ?? throw new Exception("no error")); Scene.End(); return; }
            if (encodedFile.Data is not { } encoded) continue;
            if (Audio.Decode(encoded) is not { } decoded) { Console.WriteLine($"Cannot decode {names[i]}"); Scene.End(); return; }
            sounds[i] = Audio.UseSound(names[i], decoded.Samples, decoded.Channels, decoded.Rate, 1);
        }
        if (!audioStarted && sounds[0] != 0)
        {
            Audio.Play(sounds[0], volume: 0);
            audioStarted = true;
        }
    }
    public static void End(bool focused)
    {
        if (!focused) return;
        if (music >= 0 && sounds[music] != 0)
        {
            voice.Pan = 0;
            voice.Volume = musicVolume;
            Audio.Voice("music", sounds[music], voice);
        }
        foreach (var (key, value) in loops.Pairs())
        {
            int id = key;
            var loop = value;
            if (sounds[loop.Sound] == 0) continue;
            voice.Pan = loop.Pan;
            voice.Volume = 1;
            Audio.Voice($"cue{id}", sounds[loop.Sound], voice);
        }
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
            case "music.loop": music = 8 + (payload.ToIntOrNull() ?? 0); musicVolume = 1; break;
            case "music.stop": music = -1; break;
            case "music.volume": musicVolume = payload.ToFloatOrNull() ?? 0; break;
            case "sound.play":
                int sound = payload.ToIntOrNull() ?? 0;
                if (sounds[sound] != 0) Audio.Play(sounds[sound]);
                break;
            case "spatial.play":
                var parts = payload.SplitBy(",");
                int id = parts[0].ToIntOrNull() ?? 0;
                int index = parts[1].ToIntOrNull() ?? 0;
                float pan = Pan(parts, 3);
                if (parts[2] == "1") loops[id] = new FrameSoundLoop { Sound = index, Pan = pan };
                else if (sounds[index] != 0)
                {
                    oneShot.Pan = pan;
                    Audio.Play(sounds[index], oneShot);
                }
                break;
            case "spatial.update":
                var update = payload.SplitBy(",");
                int key = update[0].ToIntOrNull() ?? 0;
                if (loops.GetOrNull(key) is { } loop) loop.Pan = Pan(update, 1);
                break;
            case "spatial.stop": loops.Remove(payload.ToIntOrNull() ?? 0); break;
        }
    }
}

class FrameSoundLoop { public required int Sound; public required float Pan; }
