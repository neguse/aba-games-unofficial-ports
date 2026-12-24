using Lub;

static class FrameMath
{
    // 行優先・行ベクトル。結果の list は入力と別にする。
    public static void Multiply(List<float> result, List<float> left, List<float> right)
    {
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
                result[row * 4 + column] = left[row * 4] * right[column]
                    + left[row * 4 + 1] * right[4 + column]
                    + left[row * 4 + 2] * right[8 + column]
                    + left[row * 4 + 3] * right[12 + column];
    }

    // 列ベクトルの行列を、行ベクトルの行列にする。
    public static List<float> Transposed(Mat4 m)
    {
        return [
            m.M00, m.M10, m.M20, m.M30,
            m.M01, m.M11, m.M21, m.M31,
            m.M02, m.M12, m.M22, m.M32,
            m.M03, m.M13, m.M23, m.M33,
        ];
    }

    public static void LookAt(List<float> result, List<float> from, List<float> to, List<float> up, float scale)
    {
        float zx = from[0] - to[0];
        float zy = from[1] - to[1];
        float zz = from[2] - to[2];
        float length = Math.Sqrt(zx * zx + zy * zy + zz * zz);
        zx /= length; zy /= length; zz /= length;
        float xx = up[1] * zz - up[2] * zy;
        float xy = up[2] * zx - up[0] * zz;
        float xz = up[0] * zy - up[1] * zx;
        length = Math.Sqrt(xx * xx + xy * xy + xz * xz);
        xx /= length; xy /= length; xz /= length;
        float yx = zy * xz - zz * xy;
        float yy = zz * xx - zx * xz;
        float yz = zx * xy - zy * xx;
        result[0] = xx * scale; result[1] = yx * scale; result[2] = zx * scale; result[3] = 0;
        result[4] = xy * scale; result[5] = yy * scale; result[6] = zy * scale; result[7] = 0;
        result[8] = xz * scale; result[9] = yz * scale; result[10] = zz * scale; result[11] = 0;
        result[12] = -(xx * from[0] + xy * from[1] + xz * from[2]) * scale;
        result[13] = -(yx * from[0] + yy * from[1] + yz * from[2]) * scale;
        result[14] = -(zx * from[0] + zy * from[1] + zz * from[2]) * scale;
        result[15] = 1;
    }
}
