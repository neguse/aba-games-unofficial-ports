// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Bonus
{
    public required string meshKey;
    public bool isExist = false;
    public static Bonus Make() =>
        new Bonus { meshKey = ActorMesh.nextKey() };
    public Vector pos = new Vector { };
    public int cnt = 0;
    public float size = 0;
    public float my = 0;
    public int num = 0;
    public Actor newActor()
    {
        return Bonus.Make();
    }

    public void init(ActorInitializer ini)
    {
    }

    public void set(int n, Vector p, float s)
    {
        num = n;
        int tn = n;
        int dig = 0;
        dig = 0;
        while (tn > 0)
        {
            tn = GameMath.integer(tn / (10));
            dig++;
        }
        pos.x = p.x - s / 2 * tn;
        pos.y = p.y;
        size = s;
        cnt = GameMath.integer(32 + s * 24);
        my = 0.03f + s * 0.2f;
        isExist = true;
    }

    public void move()
    {
        cnt--;
        if (cnt <= 0)
        {
            isExist = false;
            return;
        }

        pos.y = pos.y + (my);
        my = my * (0.95f);
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null)
    {
        LetterRender.drawNumReverse(model, tint, blend, num, pos.x, pos.y, size);
    }
}

