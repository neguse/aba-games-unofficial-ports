// Copyright 2009 Kenta Cho. Some rights reserved.

class GameState
{
    const int firstExtendScore = 1000000;
    const int maxLeft = 9;
    const int gameOverTicksBase = 300;
    public int score = 0;
    int storedMultiplier = 0;
    public int extendScore = 0;
    int nextExtendScoreOffset = 0;
    public int left = 0;
    bool storedIsInGameOver = false;
    public float gameOverTicks = 0;
    bool isButtonPressed = false;
    float ticks = 0;
    bool isAccelPressed = false;
    int bgmIndex = 0;
    int bgmIndexChange = 0;
    Random random = new Random { };

    public void SetRandomSeed(int seed)
    {
        random.SetSeed(seed);
    }

    public void Initialize()
    {
        score = 0;
        storedMultiplier = 1;
        left = 2;
        nextExtendScoreOffset = firstExtendScore;
        extendScore = nextExtendScoreOffset;
        ticks = 0;
        storedIsInGameOver = false;
        isAccelPressed = false;
        bgmIndex = random.Nextint(bgmNames.Count);
        bgmIndexChange = random.Nextint(2) * 2 - 1;
    }

    List<string> bgmNames = [
        "Gtg1",
        "Gtg2",
        "Gtg3"
    ];
    public void StartBgm()
    {
        var frame = Game.frame;
        var sound = Game.frame.sound;
        if (!frame.IsInGame())
            return;
        sound.PlayBgm(bgmNames[bgmIndex]);
        bgmIndex += bgmIndexChange;
        if (bgmIndex >= bgmNames.Count)
            bgmIndex = 0;
        else if (bgmIndex < 0)
            bgmIndex = bgmNames.Count - 1;
    }

    public void FadeoutBgm()
    {
        var sound = Game.frame.sound;
        sound.FadeoutBgm();
    }

    public void AddScoreint(int s)
    {
        var sound = Game.frame.sound;
        if (storedIsInGameOver)
            return;
        score += s * storedMultiplier;
        if (score >= extendScore)
        {
            if (left < maxLeft)
            {
                sound.PlaySe("Extend");
                left++;
            }

            nextExtendScoreOffset += firstExtendScore;
            extendScore += nextExtendScoreOffset;
        }
    }

    public void AddScoreintVector3float(int s, Vector3 p, float scale)
    {
        var plates = Game.frame.actors.plates;
        if (storedIsInGameOver)
            return;
        plates.Add(Math.Sqrt(p.X * p.X + p.Y * p.Y), Math.Atan2(p.X, p.Y), p.Z, s * storedMultiplier, scale);
        AddScoreint(s);
    }

    public void Miss()
    {
        var frame = Game.frame;
        var entry = Game.frame.entry;
        left--;
        if (left < 0)
        {
            frame.StartGameOver();
            storedIsInGameOver = true;
            gameOverTicks = gameOverTicksBase;
            isButtonPressed = true;
            if (frame.IsInGame())
                entry.RecordScore(score);
        }
    }

    public void Update()
    {
        var frame = Game.frame;
        var pad = Game.frame.pad;
        ticks += SimulationTime.Step;
        if (!isAccelPressed && ticks > 480)
            isAccelPressed = true;
        if (!storedIsInGameOver)
            return;
        if (pad.ButtonAny())
        {
            if (!isButtonPressed)
            {
                if (frame.IsInGame())
                {
                    if (gameOverTicks < gameOverTicksBase - 30)
                        frame.StartGame();
                }
                else
                {
                    frame.StartGame();
                }

                isButtonPressed = true;
            }
        }
        else
        {
            isButtonPressed = false;
        }

        gameOverTicks -= SimulationTime.Step;
        if (gameOverTicks <= 0)
            frame.StartTitle();
    }

    public void OnAccelPressed()
    {
        isAccelPressed = true;
    }

    public void Draw()
    {
        var frame = Game.frame;
        frame.LookAt(new Vector3(0, 0, 25), Vector3.Zero, new Vector3(0, 1, 0));
        Vector3 p = Letter.AddintVector3floatQuaternionfloat((int)storedMultiplier, new Vector3(28, 20, 0), 0.7f, Quaternion.Identity, 1);
        p = p with { Y = p.Y + 0.2f };
        _ = Letter.AddstringVector3floatQuaternionfloat("X", p, 0.5f, Quaternion.Identity, 1);
        _ = Letter.AddintVector3floatQuaternionfloat(score, new Vector3(28, -20, 0), 1, Quaternion.Identity, 1);
        _ = Letter.AddintVector3floatQuaternionfloat(extendScore, new Vector3(28.5f, -17.5f, 0), 0.4f, Quaternion.Identity, 1);
        if (storedIsInGameOver)
            _ = Letter.AddstringVector3floatQuaternionfloat("GAME OVER", new Vector3(-12, 0, 0), 1.5f - gameOverTicks * 0.001f, Quaternion.Identity, 1);
        else
            _ = Letter.AddintVector3floatQuaternionfloat(left, new Vector3(-28, -20, 0), 1, Quaternion.Identity, 1);
        if (!isAccelPressed && ticks > 300)
            _ = Letter.AddstringVector3floatQuaternionfloat("PRESS RT TO SPEED UP. LT TO BREAK.", new Vector3(-15, 8, 0), 0.5f, Quaternion.Identity, 1);
    }

    public void DrawLastScore()
    {
        var frame = Game.frame;
        var entry = Game.frame.entry;
        frame.LookAt(new Vector3(0, 0, 25), Vector3.Zero, new Vector3(0, 1, 0));
        _ = Letter.AddintVector3floatQuaternionfloat(entry.LastScore(), new Vector3(28, -20, 0), 1, Quaternion.Identity, 1);
    }

    public void SetMultiplier(int value)
    {
        storedMultiplier = value;
    }

    public bool IsInGameOver()
    {
        return storedIsInGameOver;
    }
}
