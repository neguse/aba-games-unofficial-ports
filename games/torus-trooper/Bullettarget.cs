// Copyright 2004 Kenta Cho. Some rights reserved.

interface BulletTarget
{
    public Vector getTargetPos();
}

class VirtualBulletTarget : BulletTarget
{
    public required Vector pos;
    public static VirtualBulletTarget Make() =>
        new VirtualBulletTarget { pos = new Vector { } };

    public Vector getTargetPos()
    {
        return pos;
    }
}
