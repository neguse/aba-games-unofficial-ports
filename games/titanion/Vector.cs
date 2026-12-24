// Copyright 2005 Kenta Cho. Some rights reserved.

class Vector
{
    public float x = 0;
    public float y = 0;

    public Vector getElement(Vector v, float min = 0, float max = 1000000)
    {
        Vector result = new Vector { };
        float lengthSquared = v.x * v.x + v.y * v.y;
        if (lengthSquared > 0.1f)
        {
            float magnitude = (x * v.x + y * v.y) / lengthSquared;
            result.x = magnitude * x;
            result.y = magnitude * y;
        }

        float size = result.vctSize();
        if ((size > 0.1f) && (size < min))
            result.opMulAssign(min / size);
        else if (size > max)
            result.opMulAssign(max / size);
        return result;
    }

    public void opAddAssign(Vector v)
    {
        x = x + (v.x);
        y = y + (v.y);
    }

    public void opMulAssign(float a)
    {
        x = x * (a);
        y = y * (a);
    }

    public void opDivAssign(float a)
    {
        x = x / (a);
        y = y / (a);
    }

    public float vctSize()
    {
        return GameMath.sqrt(x * x + y * y);
    }

    public float dist_1(Vector v)
    {
        return dist_2(v.x, v.y);
    }

    public float dist_2(float px = 0, float py = 0)
    {
        float ax = GameMath.fabs(x - px);
        float ay = GameMath.fabs(y - py);
        if (ax > ay)
            return ax + ay / 2;
        else
            return ay + ax / 2;
    }

    public bool contains_2(Vector p, float r = 1)
    {
        return contains_3(p.x, p.y, r);
    }

    public bool contains_3(float px, float py, float r = 1)
    {
        if ((((((((((px >= -x * r))) && (((px <= x * r)))))) && (((py >= -y * r)))))) && (((py <= y * r))))
            return true;
        else
            return false;
    }
}

class Vector3
{
    public float x = 0;
    public float y = 0;
    public float z = 0;

    public void rollX(float d)
    {
        float ty = y * GameMath.cos(d) - z * GameMath.sin(d);
        z = y * GameMath.sin(d) + z * GameMath.cos(d);
        y = ty;
    }

    public void rollY(float d)
    {
        float tx = x * GameMath.cos(d) - z * GameMath.sin(d);
        z = x * GameMath.sin(d) + z * GameMath.cos(d);
        x = tx;
    }

    public void opAddAssign(Vector3 v)
    {
        x = x + (v.x);
        y = y + (v.y);
        z = z + (v.z);
    }

    public void opMulAssign(float a)
    {
        x = x * (a);
        y = y * (a);
        z = z * (a);
    }

    public void opDivAssign(float a)
    {
        x = x / (a);
        y = y / (a);
        z = z / (a);
    }
}
