// Copyright 2006 Kenta Cho. Some rights reserved.

interface BulletTarget
{
    Vector getTargetPos();
}

class Barrage
{
    public List<ParserParam> parserParam = [];
    public int prevWait = 0;
    public int postWait = 0;
    public void setWait(int prevWait, int postWait)
    {
        this.prevWait = prevWait;
        this.postWait = postWait;
    }

    public void addBml_3(int p, float rank, float speed)
    {
        parserParam.Add(new ParserParam { parser = p, rank = rank, speed = speed });
    }

    public void addBml_4(string directory, string file, float rank, float speed)
    {
        addBml_3(BarrageManager.getInstance(directory, file), rank, speed);
    }

    public BulletActor addTopBullet_3(BulletPool bullets, BulletTarget target, float xr = 1)
    {
        return bullets.addTopBullet_10(parserParam, 0, 0, GameMath.PI, 0, xr, 1, target, prevWait, postWait);
    }

    public void clear()
    {
        parserParam = [];
    }
}
