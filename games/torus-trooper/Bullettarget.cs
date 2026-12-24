// Copyright 2004 Kenta Cho. Some rights reserved.

interface BulletTarget
{
    Vector getTargetPos();
}

class VirtualBulletTarget : BulletTarget
{
    public Vector pos = new Vector { };

    public Vector getTargetPos()
    {
        return pos;
    }
}
