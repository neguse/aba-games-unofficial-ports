// Copyright 2009 Kenta Cho. Some rights reserved.

class GtgFrame
{
    const string titleName = "GearToyGear";
    const int versionNum = 10;
    // TODO(tcs): a field cannot start with a call: set it in Init(), or let Random be made with new
    Random random = Random.Make();
    // TODO(tcs): give pad a value
    Pad pad;
    // TODO(tcs): give title a value
    Title title;
    // TODO(tcs): give actors a value
    public ActorPools actors;
    public float storedPauseTicks = 0;
    SimulationClock clock = new SimulationClock { };
    // TODO(tcs): give advanceUpdate a value
    Action advanceUpdate;
    // TODO(tcs): give replayStep a value
    Func<float> replayStep;
    public void Advance(float seconds)
    {
        if (state == FrameGameState.Title && replay.IsAvailable())
            clock.AdvanceReplay(seconds, 1f / 60, replayStep, advanceUpdate);
        else clock.Advance(seconds, 1f / 60, advanceUpdate);
    }
    public FrameGameState state = FrameGameState.Title;
    bool backPressed = false;
    bool startPressed = false;
    // TODO(tcs): give entry a value
    public Record entry;
    // TODO(tcs): give replay a value
    Replay replay;
    // TODO(tcs): give sound a value
    public Sound sound;
    int screenWidth = 0;
    int screenHeight = 0;
    public void Initialize()
    {
    }

    public void LoadContent()
    {
        // TODO(tcs): a function cannot be kept: an enum with a switch, or an interface
        advanceUpdate = () => Update();
        // TODO(tcs): a function cannot be kept: an enum with a switch, or an interface
        replayStep = () => replay.NextStep();
        screenWidth = 640;
        screenHeight = 480;
        ProjMatrix = (Matrix.CreatePerspectiveFieldOfView(Math.PI / 2, 640f / 480f, 0.1f, 100000)).Copy();
        Letter.Initialize(this);
        pad = new Pad { };
        replay = new Replay { };
        entry = new Record { };
        entry.Load();
        sound = new Sound { };
        sound.Initialize();
        title = Title.Make(this, pad, entry);
        actors = ActorPools.Make(this, pad, replay, entry, sound);
        StartTitle();
    }

    public void StartTitle()
    {
        clock.Reset();
        state = FrameGameState.Title;
        Start(replay.RandomSeed);
        if (replay.IsAvailable())
            actors.StartReplay();
        else
            actors.StartTitle();
        title.Initialize();
        sound.StopBgm();
    }

    public void StartGame()
    {
        clock.Reset();
        state = FrameGameState.InGame;
        int randomSeed = random.Next();
        replay.RandomSeed = randomSeed;
        Start(randomSeed);
        actors.StartRecord();
        storedPauseTicks = -1;
        startPressed = true;
    }

    public void StartGameOver()
    {
        sound.FadeoutBgm();
    }

    public void Start(int randomSeed)
    {
        actors.Start(randomSeed);
        backPressed = true;
    }

    public void Update()
    {
        entry.Update();
        sound.Update();
        pad.Update();
        bool bp = false;
        if (pad.ButtonBack())
        {
            if (!backPressed)
                bp = true;
            backPressed = true;
        }
        else
        {
            backPressed = false;
        }

        switch (state)
        {
            case FrameGameState.Title:
                if (bp)
                {
                    Exit();
                    return;
                }

                if (replay.IsAvailable())
                    UpdateInGame();
                else
                    actors.UpdateField();
                title.Update();
                break;
            case FrameGameState.InGame:
                if (bp)
                {
                    StartTitle();
                    return;
                }

                if (pad.ButtonStart())
                {
                    if (!startPressed)
                    {
                        startPressed = true;
                        if (storedPauseTicks < 0)
                            storedPauseTicks = 0;
                        else
                            storedPauseTicks = -1;
                    }
                }
                else
                {
                    startPressed = false;
                }

                if (storedPauseTicks >= 0)
                    storedPauseTicks += SimulationTime.Step;
                UpdateInGame();
                break;
        }
    }

    void UpdateInGame()
    {
        if (storedPauseTicks < 0)
            actors.Update();
    }

    public Matrix ViewMatrix = (Matrix.Identity()).Copy();
    public Matrix ProjMatrix = (Matrix.Identity()).Copy();
    public float ShadowDepthOffset = 0;
    public List<Vector3> LightColors = GtgArrays.Make(24, () => new Vector3 { });
    public string Technique = "EdgeTech";
    public bool DepthEnabled = true;
    public void ChangeTechnique(string name)
    {
        Technique = name;
    }

    public void Draw()
    {
        if (!GtgRender.Begin())
            return;
        ChangeTechnique("EdgeTech");
        if (state == FrameGameState.Title && !replay.IsAvailable())
        {
            ChangeTechnique("DepthTech");
            GtgRender.BeginMain();
            actors.DrawField();
            ChangeTechnique("LetterTech");
            DepthEnabled = false;
            title.Draw();
            actors.DrawScore();
            Letter.Draw();
            DepthEnabled = true;
            GtgRender.EndPass();
            return;
        }

        GtgRender.BeginEdge();
        actors.DrawEdge();
        GtgRender.EndPass();
        GtgRender.BeginBloom();
        ChangeTechnique("ParticleBloomTech");
        actors.DrawParticle();
        ChangeTechnique("BloomTech");
        actors.DrawBloom();
        GtgRender.EndPass();
        GtgRender.BeginMain();
        ChangeTechnique("DepthTech");
        actors.Draw();
        ChangeTechnique("ParticleTech");
        actors.DrawParticle();
        ChangeTechnique("LetterTech");
        DepthEnabled = false;
        if (state == FrameGameState.Title)
        {
            title.Draw();
            actors.DrawScore();
        }
        else
            actors.DrawGameState();
        if (storedPauseTicks >= 0 && storedPauseTicks % 60 < 30)
            _ = Letter.AddstringVector3floatQuaternionfloat("PAUSE", new Vector3 { X = -3, Y = -4, Z = 0 }, 0.7f, Quaternion.Identity(), 1);
        Letter.Draw();
        GtgRender.Composite(this);
        DepthEnabled = true;
        GtgRender.EndPass();
    }

    public void LookAt(Vector3 from, Vector3 to, Vector3 up)
    {
        ViewMatrix = (Matrix.CreateLookAt((from).Copy(), (to).Copy(), (up).Copy())).Copy();
    }

    public void Exit()
    {
        Scene.End();
    }

    public void Seed(int seed)
    {
        random = Random.Make(seed);
    }

    public void LoadScores(string text)
    {
        GtgPreference.Load(entry, text);
    }

    public void SaveScores()
    {
        GtgPreference.Save(entry);
    }

    public int PauseTicks()
    {
        return (int)storedPauseTicks;
    }

    public bool IsInGame()
    {
        return (state == FrameGameState.InGame);
    }
}

enum FrameGameState
{
    Title,
    InGame,
};

static class FrameGameStateNumbers
{
    public static int Number(this FrameGameState name) => name switch
    {
        FrameGameState.Title => 0,
        FrameGameState.InGame => 1,
    };
}
