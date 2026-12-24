// Copyright 2009 Kenta Cho. Some rights reserved.

class GameState
{
    const int firstExtendScore = 1000000;
    const int maxLeft = 9;
    const int gameOverTicksBase = 300;
    public required GtgFrame Frame;
    public required Pad Pad;
    public required Record Entry;
    public required Sound Sound;
    public required PlatePool Plates;
    public int score = 0;
    int storedMultiplier = 0;
    int extendScore = 0;
    int nextExtendScoreOffset = 0;
    public int left = 0;
    bool storedIsInGameOver = false;
    public float gameOverTicks = 0;
    bool isButtonPressed = false;
    float ticks = 0;
    bool isAccelPressed = false;
    int bgmIndex = 0;
    int bgmIndexChange = 0;
    // TODO(tcs): give random a value
    Random random;

    public void SetRandomSeed(int seed)
    {
        random = Random.Make(seed);
    }

    public void Initialize()
    {
        score = 0;
        storedMultiplier = 1;
        left = 2;
        {
            nextExtendScoreOffset = firstExtendScore;
            extendScore = nextExtendScoreOffset;
        }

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
        if (!Frame.IsInGame())
            return;
        Sound.PlayBgm(bgmNames[(bgmIndex)]);
        bgmIndex += bgmIndexChange;
        if (bgmIndex >= bgmNames.Count)
            bgmIndex = 0;
        else if (bgmIndex < 0)
            bgmIndex = bgmNames.Count - 1;
    }

    public void FadeoutBgm()
    {
        Sound.FadeoutBgm();
    }

    public void AddScoreint(int s)
    {
        if (storedIsInGameOver)
            return;
        score += s * storedMultiplier;
        if (score >= extendScore)
        {
            if (left < maxLeft)
            {
                Sound.PlaySe("Extend");
                left++;
            }

            nextExtendScoreOffset += firstExtendScore;
            extendScore += nextExtendScoreOffset;
        }
    }

    public void AddScoreintVector3float(int s, Vector3 p, float scale)
    {
        if (storedIsInGameOver)
            return;
        Plates.Add(Math.Sqrt(p.X * p.X + p.Y * p.Y), Math.Atan2(p.X, p.Y), p.Z, s * storedMultiplier, scale);
        AddScoreint(s);
    }

    public void Miss()
    {
        left--;
        if (left < 0)
        {
            Frame.StartGameOver();
            storedIsInGameOver = true;
            gameOverTicks = gameOverTicksBase;
            isButtonPressed = true;
            if (Frame.IsInGame())
                Entry.RecordScore(score);
        }
    }

    public void Update()
    {
        ticks += SimulationTime.Step;
        if (!isAccelPressed && ticks > 480)
            isAccelPressed = true;
        if (!storedIsInGameOver)
            return;
        if (Pad.ButtonAny())
        {
            if (!isButtonPressed)
            {
                if (Frame.IsInGame())
                {
                    if (gameOverTicks < gameOverTicksBase - 30)
                        Frame.StartGame();
                }
                else
                {
                    Frame.StartGame();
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
            Frame.StartTitle();
    }

    public void OnAccelPressed()
    {
        isAccelPressed = true;
    }

    public void Draw()
    {
        Frame.LookAt(new Vector3 { X = 0, Y = 0, Z = 25 }, (Vector3.Zero()).Copy(), new Vector3 { X = 0, Y = 1, Z = 0 });
        Vector3 p = (Letter.AddintVector3floatQuaternionfloat((int)storedMultiplier, new Vector3 { X = 28, Y = 20, Z = 0 }, 0.7f, (Quaternion.Identity()).Copy(), 1)).Copy();
        p.Y += 0.2f;
        _ = Letter.AddstringVector3floatQuaternionfloat("X", (p).Copy(), 0.5f, (Quaternion.Identity()).Copy(), 1);
        _ = Letter.AddintVector3floatQuaternionfloat(score, new Vector3 { X = 28, Y = -20, Z = 0 }, 1, (Quaternion.Identity()).Copy(), 1);
        _ = Letter.AddintVector3floatQuaternionfloat(extendScore, new Vector3 { X = 28.5f, Y = -17.5f, Z = 0 }, 0.4f, (Quaternion.Identity()).Copy(), 1);
        if (storedIsInGameOver)
            _ = Letter.AddstringVector3floatQuaternionfloat("GAME OVER", new Vector3 { X = -12, Y = 0, Z = 0 }, 1.5f - gameOverTicks * 0.001f, (Quaternion.Identity()).Copy(), 1);
        else
            _ = Letter.AddintVector3floatQuaternionfloat(left, new Vector3 { X = -28, Y = -20, Z = 0 }, 1, (Quaternion.Identity()).Copy(), 1);
        if (!isAccelPressed && ticks > 300)
            _ = Letter.AddstringVector3floatQuaternionfloat("PRESS RT TO SPEED UP. LT TO BREAK.", new Vector3
            {
                X = -15,
                Y = 8,
                Z = 0,
            }, 0.5f, (Quaternion.Identity()).Copy(), 1);
    }

    public void DrawLastScore()
    {
        Frame.LookAt(new Vector3 { X = 0, Y = 0, Z = 25 }, (Vector3.Zero()).Copy(), new Vector3 { X = 0, Y = 1, Z = 0 });
        _ = Letter.AddintVector3floatQuaternionfloat(Entry.LastScore(), new Vector3 { X = 28, Y = -20, Z = 0 }, 1, (Quaternion.Identity()).Copy(), 1);
    }

    // TODO(tcs): make this property two methods, or a field
    public int Multiplier()
    {
        set
        {
            storedMultiplier = value;
        }
    }

    public bool IsInGameOver()
    {
        return storedIsInGameOver;
    }
}
