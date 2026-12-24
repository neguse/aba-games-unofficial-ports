// XNA の Vector2、Vector3、Vector4、Quaternion、Matrix、Color。計算の式は XNA の float の式のまま。

record struct Vector2(float X, float Y)
{
    public static readonly Vector2 Zero = new Vector2(0, 0);

    public static Vector2 Transform(Vector2 v, Matrix m)
    {
        return new Vector2(v.X * m.M[0] + v.Y * m.M[4] + m.M[12], v.X * m.M[1] + v.Y * m.M[5] + m.M[13]);
    }

    public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator -(Vector2 a) => new Vector2(-a.X, -a.Y);
    public static Vector2 operator *(Vector2 a, float b) => new Vector2(a.X * b, a.Y * b);
    public static Vector2 operator /(Vector2 a, float b) => new Vector2(a.X / b, a.Y / b);
    public static Vector2 operator *(float b, Vector2 a) => a * b;
    public static float Dot(Vector2 a, Vector2 b) => a.X * b.X + a.Y * b.Y;
    public float LengthSquared() => Dot(this, this);
    public float Length() => Math.Sqrt(LengthSquared());
    public Vector2 Normalize() => this / Length();
    public static float Distance(Vector2 a, Vector2 b) => (a - b).Length();
}

record struct Vector3(float X, float Y, float Z)
{
    public static readonly Vector3 Zero = new Vector3(0, 0, 0);
    public static readonly Vector3 Up = new Vector3(0, 1, 0);
    public static readonly Vector3 Backward = new Vector3(0, 0, 1);
    public static readonly Vector3 Forward = new Vector3(0, 0, -1);

    public static Vector3 FromVector2(Vector2 xy, float z) => new Vector3(xy.X, xy.Y, z);
    public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector3 operator -(Vector3 a) => new Vector3(-a.X, -a.Y, -a.Z);
    public static Vector3 operator *(Vector3 a, float b) => new Vector3(a.X * b, a.Y * b, a.Z * b);
    public static Vector3 operator /(Vector3 a, float b) => new Vector3(a.X / b, a.Y / b, a.Z / b);
    public static Vector3 operator *(float b, Vector3 a) => a * b;
    public static float Dot(Vector3 a, Vector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    public float LengthSquared() => Dot(this, this);
    public float Length() => Math.Sqrt(LengthSquared());
    public Vector3 Normalize() => this / Length();
    public static float Distance(Vector3 a, Vector3 b) => (a - b).Length();
    public static Vector3 Reflect(Vector3 v, Vector3 n) => v - n * (2 * Dot(v, n));

    public static Vector3 Cross(Vector3 a, Vector3 b)
    {
        return new Vector3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
    }

    public static Vector3 TransformVector3Matrix(Vector3 v, Matrix m)
    {
        return new Vector3(
            v.X * m.M[0] + v.Y * m.M[4] + v.Z * m.M[8] + m.M[12],
            v.X * m.M[1] + v.Y * m.M[5] + v.Z * m.M[9] + m.M[13],
            v.X * m.M[2] + v.Y * m.M[6] + v.Z * m.M[10] + m.M[14]);
    }

    public static Vector3 TransformVector3Quaternion(Vector3 v, Quaternion q)
    {
        return TransformVector3Matrix(v, Matrix.CreateFromQuaternion(q));
    }
}

record struct Vector4(float X, float Y, float Z, float W)
{
    public static readonly Vector4 Zero = new Vector4(0, 0, 0, 0);

    public static Vector4 FromVector3(Vector3 xyz, float w) => new Vector4(xyz.X, xyz.Y, xyz.Z, w);
    public static Vector4 Transform(Vector3 v, Matrix m) => TransformVector4Matrix(FromVector3(v, 1), m);

    public static Vector4 TransformVector4Matrix(Vector4 v, Matrix m)
    {
        return new Vector4(
            v.X * m.M[0] + v.Y * m.M[4] + v.Z * m.M[8] + v.W * m.M[12],
            v.X * m.M[1] + v.Y * m.M[5] + v.Z * m.M[9] + v.W * m.M[13],
            v.X * m.M[2] + v.Y * m.M[6] + v.Z * m.M[10] + v.W * m.M[14],
            v.X * m.M[3] + v.Y * m.M[7] + v.Z * m.M[11] + v.W * m.M[15]);
    }

    public static Vector4 operator +(Vector4 a, Vector4 b) => new Vector4(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    public static Vector4 operator -(Vector4 a, Vector4 b) => new Vector4(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    public static Vector4 operator -(Vector4 a) => new Vector4(-a.X, -a.Y, -a.Z, -a.W);
    public static Vector4 operator *(Vector4 a, float b) => new Vector4(a.X * b, a.Y * b, a.Z * b, a.W * b);
    public static Vector4 operator /(Vector4 a, float b) => new Vector4(a.X / b, a.Y / b, a.Z / b, a.W / b);
    public static Vector4 operator *(float b, Vector4 a) => a * b;
    public static float Dot(Vector4 a, Vector4 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    public float LengthSquared() => Dot(this, this);
    public float Length() => Math.Sqrt(LengthSquared());
    public Vector4 Normalize() => this / Length();
    public static float Distance(Vector4 a, Vector4 b) => (a - b).Length();
}

record struct Quaternion(float X, float Y, float Z, float W)
{
    public static readonly Quaternion Identity = new Quaternion(0, 0, 0, 1);

    public Quaternion Normalize()
    {
        float n = Math.Sqrt(X * X + Y * Y + Z * Z + W * W);
        return new Quaternion(X / n, Y / n, Z / n, W / n);
    }

    public static Quaternion Concatenate(Quaternion a, Quaternion b) => b * a;

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        return new Quaternion(
            a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
            a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
            a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W,
            a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z);
    }

    public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
    {
        float s = Math.Sin(angle / 2);
        return new Quaternion(axis.X * s, axis.Y * s, axis.Z * s, Math.Cos(angle / 2));
    }

    public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
    {
        float sr = Math.Sin(roll / 2);
        float cr = Math.Cos(roll / 2);
        float sp = Math.Sin(pitch / 2);
        float cp = Math.Cos(pitch / 2);
        float sy = Math.Sin(yaw / 2);
        float cy = Math.Cos(yaw / 2);
        return new Quaternion(
            cy * sp * cr + sy * cp * sr,
            sy * cp * cr - cy * sp * sr,
            cy * cp * sr - sy * sp * cr,
            cy * cp * cr + sy * sp * sr);
    }

    public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
    {
        float sign = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W >= 0 ? 1 : -1;
        var q = new Quaternion(
            (1 - t) * a.X + sign * t * b.X,
            (1 - t) * a.Y + sign * t * b.Y,
            (1 - t) * a.Z + sign * t * b.Z,
            (1 - t) * a.W + sign * t * b.W);
        float inv = 1 / Math.Sqrt(q.X * q.X + q.Y * q.Y + q.Z * q.Z + q.W * q.W);
        return new Quaternion(q.X * inv, q.Y * inv, q.Z * inv, q.W * inv);
    }
}

// 行ごとに並べた 4x4 の行列。作った後は変えない。
class Matrix
{
    public List<float> M = Lists.Repeat(0f, 16);

    public static Matrix Identity()
    {
        var m = new Matrix { };
        for (int i = 0; i < 4; i++)
            m.M[i * 5] = 1;
        return m;
    }

    public static Matrix Multiply(Matrix a, Matrix b)
    {
        var m = new Matrix { };
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                for (int k = 0; k < 4; k++)
                    m.M[y * 4 + x] += a.M[y * 4 + k] * b.M[k * 4 + x];
        return m;
    }

    public static Matrix CreateTranslationVector3(Vector3 p) => CreateTranslationfloatfloatfloat(p.X, p.Y, p.Z);

    public static Matrix CreateTranslationfloatfloatfloat(float x, float y, float z)
    {
        var m = Identity();
        m.M[12] = x;
        m.M[13] = y;
        m.M[14] = z;
        return m;
    }

    public static Matrix CreateScalefloat(float s) => CreateScalefloatfloatfloat(s, s, s);

    public static Matrix CreateScalefloatfloatfloat(float x, float y, float z)
    {
        var m = Identity();
        m.M[0] = x;
        m.M[5] = y;
        m.M[10] = z;
        return m;
    }

    public static Matrix CreateFromQuaternion(Quaternion q)
    {
        var m = Identity();
        float xx = q.X * q.X;
        float yy = q.Y * q.Y;
        float zz = q.Z * q.Z;
        float xy = q.X * q.Y;
        float xz = q.X * q.Z;
        float yz = q.Y * q.Z;
        float xw = q.X * q.W;
        float yw = q.Y * q.W;
        float zw = q.Z * q.W;
        m.M[0] = 1 - 2 * (yy + zz);
        m.M[1] = 2 * (xy + zw);
        m.M[2] = 2 * (xz - yw);
        m.M[4] = 2 * (xy - zw);
        m.M[5] = 1 - 2 * (xx + zz);
        m.M[6] = 2 * (yz + xw);
        m.M[8] = 2 * (xz + yw);
        m.M[9] = 2 * (yz - xw);
        m.M[10] = 1 - 2 * (xx + yy);
        return m;
    }

    public static Matrix CreateFromYawPitchRoll(float y, float p, float r)
    {
        return CreateFromQuaternion(Quaternion.CreateFromYawPitchRoll(y, p, r));
    }

    public static Matrix CreateFromAxisAngle(Vector3 axis, float angle)
    {
        return CreateFromQuaternion(Quaternion.CreateFromAxisAngle(axis, angle));
    }

    public static Matrix CreateLookAt(Vector3 eye, Vector3 target, Vector3 up)
    {
        Vector3 z = (eye - target).Normalize();
        Vector3 x = Vector3.Cross(up, z).Normalize();
        Vector3 y = Vector3.Cross(z, x);
        var m = Identity();
        m.M[0] = x.X;
        m.M[1] = y.X;
        m.M[2] = z.X;
        m.M[4] = x.Y;
        m.M[5] = y.Y;
        m.M[6] = z.Y;
        m.M[8] = x.Z;
        m.M[9] = y.Z;
        m.M[10] = z.Z;
        m.M[12] = -Vector3.Dot(x, eye);
        m.M[13] = -Vector3.Dot(y, eye);
        m.M[14] = -Vector3.Dot(z, eye);
        return m;
    }

    public static Matrix CreatePerspectiveFieldOfView(float fov, float aspect, float near, float far)
    {
        var m = new Matrix { };
        float y = 1 / Math.Tan(fov / 2);
        m.M[0] = y / aspect;
        m.M[5] = y;
        m.M[10] = far / (near - far);
        m.M[11] = -1;
        m.M[14] = near * far / (near - far);
        return m;
    }
}

// 0 から 255 の色 (XNA の Color)。
record struct Color32(int R, int G, int B, int A);

record struct VertexPositionColor(Vector3 Position, Color32 Color);
