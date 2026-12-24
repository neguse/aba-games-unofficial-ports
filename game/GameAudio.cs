using Lub;
using Lubx;

// BGM と効果音。
// 音のファイルは audio/<名前>.<拡張子> で、名前は GameProfile.Music / Sounds、BGM の拡張子は GameProfile.MusicExtension (効果音は wav)。
// 効果音は GameProfile.Channels の channel ごとに 1 つ鳴り、同じ channel の次の音は前の音を止める。
// Update を毎フレーム呼んで、鳴らしている音を宣言し続ける (宣言が途切れた音は止まる)。
static class GameAudio
{
    const float FadeSeconds = 1.28f;

    static int music = -1;
    static int generation = 0;
    static bool musicLoop = false;
    static float fade = -1;
    static string musicKey = "";
    // channel → (効果音の番号, 声の key)
    static readonly Dictionary<int, int> channelSounds = [];
    static readonly Dictionary<int, string> channelKeys = [];

    public static void PlayMusic(int track, bool loop)
    {
        if (track < 0 || track >= GameProfile.Music.Count)
            return;
        music = track;
        musicLoop = loop;
        fade = -1;
        generation++;
        musicKey = $"aba.music.{generation}";
    }

    public static void StopMusic()
    {
        music = -1;
        fade = -1;
    }

    public static void FadeMusic()
    {
        if (music >= 0)
            fade = FadeSeconds;
    }

    public static void Play(int sound)
    {
        if (sound < 0 || sound >= GameProfile.Sounds.Count)
            return;
        int channel = GameProfile.Channels[sound];
        channelSounds[channel] = sound;
        generation++;
        channelKeys[channel] = $"aba.se.{generation}";
    }

    public static void Stop(int sound)
    {
        if (sound < 0 || sound >= GameProfile.Sounds.Count)
            return;
        int channel = GameProfile.Channels[sound];
        channelSounds.Remove(channel);
        channelKeys.Remove(channel);
    }

    static SoundRef? Clip(string name, string extension)
    {
        string path = $"audio/{name}.{extension}";
        return extension == "ogg" ? Assets.Ogg($"aba.clip.{name}", path) : Assets.Wav($"aba.clip.{name}", path);
    }

    public static void Update(float dt)
    {
        if (music >= 0)
        {
            if (Clip(GameProfile.Music[music], GameProfile.MusicExtension) is { } clip)
                Audio.Voice(musicKey, clip, volume: fade < 0 ? 1 : Math.Clamp(fade / FadeSeconds, 0, 1), loop: musicLoop);
            if (fade >= 0)
            {
                fade -= Math.Max(0, dt);
                if (fade <= 0)
                {
                    music = -1;
                    fade = -1;
                }
            }
        }
        foreach (var (key, value) in channelSounds.Pairs())
        {
            if (Clip(GameProfile.Sounds[value], "wav") is { } clip)
                Audio.Voice(channelKeys[key], clip, volume: 1, loop: false);
        }
    }
}
