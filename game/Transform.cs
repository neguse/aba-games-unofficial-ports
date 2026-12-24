static class Transform
{
    public static List<float> Identity() { return [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]; }
    public static List<float> Copy(List<float> src)
    {
        var dst = Lists.Repeat(0.0f, 16);
        for (int i = 0; i < 16; i++) dst[i] = src[i];
        return dst;
    }
    public static List<float> Multiply(List<float> matrix, List<float> right)
    {
        var result = Lists.Repeat(0.0f, 16);
        for (int i = 0; i < 16; i++) result[i] = 0;
        for (int column = 0; column < 4; column++)
            for (int row = 0; row < 4; row++)
                for (int k = 0; k < 4; k++) result[column * 4 + row] += matrix[k * 4 + row] * right[column * 4 + k];
        return result;
    }
    public static List<float> Translate(List<float> source, float x, float y, float z)
    {
        var matrix = Copy(source);
        for (int i = 0; i < 4; i++) matrix[12 + i] += matrix[i] * x + matrix[4 + i] * y + matrix[8 + i] * z;
        return matrix;
    }
    public static List<float> Scale(List<float> source, float x, float y, float z)
    {
        var matrix = Copy(source);
        for (int i = 0; i < 4; i++) { matrix[i] *= x; matrix[4 + i] *= y; matrix[8 + i] *= z; }
        return matrix;
    }
    public static List<float> Rotate(List<float> matrix, float degrees, float x, float y, float z)
    {
        float length = Math.Sqrt(x * x + y * y + z * z);
        if (length == 0) return matrix;
        x /= length; y /= length; z /= length;
        float c = Math.Cos(degrees * (GameMath.PI / 180));
        float s = Math.Sin(degrees * (GameMath.PI / 180));
        float t = 1 - c;
        return Multiply(matrix, [
            t*x*x+c, t*x*y+s*z, t*x*z-s*y, 0,
            t*x*y-s*z, t*y*y+c, t*y*z+s*x, 0,
            t*x*z+s*y, t*y*z-s*x, t*z*z+c, 0, 0,0,0,1 ]);
    }
    public static List<float> Perspective(float far = 1000, float scale = 1)
    {
        return [scale,0,0,0, 0,4f/3 * scale,0,0, 0,0,-far/(far - 0.1f),-1, 0,0,-far * 0.1f/(far - 0.1f),0];
    }
    public static List<float> LookAt(List<float> matrix, float ex, float ey, float ez, float lx, float ly, float lz, float ux, float uy, float uz)
    {
        float fx = lx - ex;
        float fy = ly - ey;
        float fz = lz - ez;
        float length = Math.Sqrt(fx * fx + fy * fy + fz * fz);
        fx /= length; fy /= length; fz /= length;
        float sx = fy * uz - fz * uy;
        float sy = fz * ux - fx * uz;
        float sz = fx * uy - fy * ux;
        length = Math.Sqrt(sx * sx + sy * sy + sz * sz);
        sx /= length; sy /= length; sz /= length;
        float tx = sy * fz - sz * fy;
        float ty = sz * fx - sx * fz;
        float tz = sx * fy - sy * fx;
        matrix = Multiply(matrix, [sx, tx, -fx, 0, sy, ty, -fy, 0, sz, tz, -fz, 0, 0, 0, 0, 1]);
        return Translate(matrix, -ex, -ey, -ez);
    }
    public static List<float> Ortho()
    {
        return [1f/320,0,0,0, 0,-1f/240,0,0, 0,0,-0.5f,0, -1,1,0.5f,1];
    }
}
