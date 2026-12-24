// Copyright 2004 Kenta Cho. Some rights reserved.

static class Bullet
{
    public static Rand random = new Rand { };
    public static Vector target = new Vector { };
    public static void setRandSeed(int value)
    {
        random.setSeed(value);
    }

    public static List<PatternState> createRunner(int pattern)
    {
        List<PatternState> states = [];
        PatternRunner.Start(states, pattern);
        return states;
    }
}
