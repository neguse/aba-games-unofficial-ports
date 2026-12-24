// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

static class TokenState
{
    static int nextMesh = 0;
    public static string nextMeshKey()
    {
        string meshKey = $"{nextMesh}"; nextMesh++;
        return meshKey;
    }

    public static void stepForward(Vector pos, float deg, float speed)
    {
        pos.x = pos.x - (GameMath.sin(deg) * speed);
        pos.y = pos.y + (GameMath.cos(deg) * speed);
    }
}
