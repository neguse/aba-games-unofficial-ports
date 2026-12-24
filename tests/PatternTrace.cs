using Lub;

class TraceBody : PatternBody
{
    public required int Id;
    public required TraceWorld World;
    public bool Alive = true;
    public float X = 0;
    public float Y = 0;
    public required float Direction;
    public required float Speed;
    public float AccelX = 0;
    public float AccelY = 0;
    public float Aim = 0;
    public required float Rank;
    public List<PatternState> Scripts = [];
    public float GetDirection() => Direction;
    public void SetDirection(float value) { Direction = value; }
    public float GetSpeed() => Speed;
    public void SetSpeed(float value) { Speed = value; }
    public float GetAccelX() => AccelX;
    public void SetAccelX(float value) { AccelX = value; }
    public float GetAccelY() => AccelY;
    public void SetAccelY(float value) { AccelY = value; }
    public float GetAim() => Aim;
    public float GetRank() => Rank;
    public float GetTurn() => World.Turn;
    public float RandomValue() => World.RandomValue();

    public void Fire(float direction, float speed, int program, List<float> args)
    {
        int id = program < 0 ? -1 : World.Bodies.Count;
        Console.WriteLine($"F {World.Turn} {Id} {id} {direction} {speed}");
        if (program < 0) return;
        World.Bodies.Add(new TraceBody
        {
            Id = id,
            World = World,
            Direction = direction,
            Speed = speed,
            Rank = Rank,
            X = X,
            Y = Y,
            Scripts = [BarrageCode.Create(program, args)],
        });
    }

    public void Vanish()
    {
        Alive = false;
        Console.WriteLine($"V {World.Turn} {Id}");
    }
}

class TraceWorld
{
    public List<TraceBody> Bodies = [];
    public float Turn = 0;
    int randomState = 123;

    public float RandomValue()
    {
        randomState = (randomState * 25173 + 13849) & 65535;
        return randomState / 65536f;
    }
}

// 弾幕 1 つを動かし、発射、消滅、弾の動きを 1 行ずつ書く。
// 引数は、弾幕の名前、難しさ (0 から 1)、動かす turn の数。
static class PatternTrace
{
    static void Main()
    {
        var args = App.Args();
        var world = new TraceWorld { };
        var first = new TraceBody { Id = 0, World = world, Direction = 270, Speed = 1, Rank = args[1].ToFloatOrNull() ?? 0 };
        PatternRunner.Start(first.Scripts, BarrageCode.Find(args[0]));
        world.Bodies.Add(first);
        int turns = args[2].ToIntOrNull() ?? 0;
        for (int turn = 0; turn < turns; turn++)
        {
            world.Turn = turn;
            int count = world.Bodies.Count;
            for (int i = 0; i < count; i++)
            {
                var b = world.Bodies[i];
                if (!b.Alive) continue;
                b.Aim = 200 + (turn % 113) * 0.25f;
                if (!PatternRunner.Ended(b.Scripts)) PatternRunner.Run(b.Scripts, b);
                b.X += Math.Sin(b.Direction * 0.017453292f) * b.Speed + b.AccelX;
                b.Y += Math.Cos(b.Direction * 0.017453292f) * b.Speed - b.AccelY;
                int ended = PatternRunner.Ended(b.Scripts) ? 1 : 0;
                Console.WriteLine($"B {turn} {b.Id} {b.Direction} {b.Speed} {b.AccelX} {b.AccelY} {ended} {b.X} {b.Y}");
            }
        }
    }
}
