using Lub;

static class FrameHost
{
    static readonly List<string> names = [SoundManager.names[0].Replace(".wav", ""), SoundManager.names[1].Replace(".wav", ""), SoundManager.names[2].Replace(".wav", ""), SoundManager.names[3].Replace(".wav", ""), SoundManager.names[4].Replace(".wav", ""), SoundManager.names[5].Replace(".wav", ""), SoundManager.names[6].Replace(".wav", ""), SoundManager.names[7].Replace(".wav", ""), SoundManager.names[8].Replace(".wav", ""), SoundManager.names[9].Replace(".wav", ""), "tt1", "tt2", "tt3", "tt4"];
    static readonly List<int> sounds = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
    static readonly List<int> channels = [0, 1, 1, 2, 3, 4, 4, 5, 6, 7];
    static readonly List<int> playing = [-1, -1, -1, -1, -1, -1, -1, -1];
    // TODO(tcs): fill this list: every item needs a value
    static readonly List<string> soundKeys = [];
    static int generation = 0;
    // TODO(tcs): VoiceOpts is gone: arguments take its place
    static readonly VoiceOpts voice = new VoiceOpts { };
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
        var scoresFile = Io.LoadText($"{saveRoot}/scores.txt");
        if (scoresFile.Status == IoStatus.Pending) return;
        loaded = true;
        if (scoresFile.Text is { } scores)
        {
            Game.manager.prefManager.load(scores);
            Game.manager.titleManager.start();
        }
        if (Io.LoadText($"{saveRoot}/replay.txt").Text is { } text)
        {
            var data = new ReplayData { };
            if (data.decode(text))
            {
                Game.savedReplay = text;
                savedReplay = text;
                Game.manager.inGameState._replayData = data;
                Game.manager.startTitle();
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
    public static void Begin()
    {
        if (!loaded) LoadSaves();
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
    public static void End(bool focused, float dt)
    {
        SaveReplay();
        if (!focused) return;
        if (music >= 0 && sounds[music] != 0)
        {
            voice.Loop = true;
            voice.Volume = fade < 0 ? 1 : Math.Max(0, fade / 2);
            Audio.Voice("music", sounds[music], voice);
            if (fade >= 0) { fade -= dt; if (fade <= 0) music = -1; }
        }
        voice.Loop = false; voice.Volume = 1;
        for (int channel = 0; channel < playing.Count; channel++)
        {
            int index = playing[channel];
            if (index >= 0 && sounds[index] != 0) Audio.Voice(soundKeys[channel], sounds[index], voice);
        }
    }
    public static void Send(string topic, string payload)
    {
        switch (topic)
        {
            case "scores.save": Save("scores", payload); break;
            case "music.loop": music = 10 + (payload.ToIntOrNull() ?? 0); fade = -1; break;
            case "music.stop": music = -1; break;
            case "music.fade": fade = 2; break;
            case "sound.play":
                int index = payload.ToIntOrNull() ?? 0;
                playing[channels[index]] = index;
                soundKeys[channels[index]] = $"se{channels[index]}-{generation}";
                generation++;
                break;
        }
    }
}
