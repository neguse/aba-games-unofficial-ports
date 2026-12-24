// Copyright 2009 Kenta Cho. Some rights reserved.

class GtgFrame
{
    const string titleName = "GearToyGear";
    const int versionNum = 10;
    Random random = new Random { };
    public Pad pad = new Pad { };
    Title title = new Title { };
    public ActorPools actors = new ActorPools { };
    public float storedPauseTicks = 0;
    SimulationClock clock = new SimulationClock { };
    public void Advance(float seconds)
    {
        if (state == FrameGameState.Title && replay.IsAvailable())
        {
            clock.BeginReplay(seconds, 1f / 60);
            while (clock.NextReplay(replay.NextStep())) Update();
        }
        else
        {
            clock.Begin(seconds, 1f / 60);
            while (clock.Next()) Update();
        }
    }
    public FrameGameState state = FrameGameState.Title;
    bool backPressed = false;
    bool startPressed = false;
    public Record entry = new Record { };
    public Replay replay = new Replay { };
    public Sound sound = new Sound { };
    public void LoadContent()
    {
        random.SetSeed(1);
        ProjMatrix = Matrix.CreatePerspectiveFieldOfView(Math.PI / 2, 640f / 480f, 0.1f, 100000);
        Letter.Initialize();
        entry.Load();
        title.Init();
        actors.Init();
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

    public Matrix ViewMatrix = new Matrix { };
    public Matrix ProjMatrix = new Matrix { };
    public float ShadowDepthOffset = 0;
    public List<Vector3> LightColors = Lists.Repeat(Vector3.Zero, 24);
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
            _ = Letter.AddstringVector3floatQuaternionfloat("PAUSE", new Vector3(-3, -4, 0), 0.7f, Quaternion.Identity, 1);
        Letter.Draw();
        GtgRender.Composite(this);
        DepthEnabled = true;
        GtgRender.EndPass();
    }

    public void LookAt(Vector3 from, Vector3 to, Vector3 up)
    {
        ViewMatrix = Matrix.CreateLookAt(from, to, up);
    }

    public void Exit()
    {
        Scene.End();
    }

    public void Seed(int seed)
    {
        random.SetSeed(seed);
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
}

static class FrameGameStateNumbers
{
    public static int Number(this FrameGameState name) => name switch
    {
        FrameGameState.Title => 0,
        FrameGameState.InGame => 1,
    };
}
