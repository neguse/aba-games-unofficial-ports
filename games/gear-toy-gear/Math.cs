class Vector2
{
    public static Vector2 Transform(Vector2 v, Matrix m)
    {
        return new Vector2 { X = v.X * m.M[(0)] + v.Y * m.M[(4)] + m.M[(12)], Y = v.X * m.M[(1)] + v.Y * m.M[(5)] + m.M[(13)] };
    }

    public float X = 0;
    public float Y = 0;

    public Vector2 Copy()
    {
        return new Vector2 { X = X, Y = Y };
    }

    public void Set(Vector2 value)
    {
        X = value.X;
        Y = value.Y;
    }

    public static Vector2 Zero()
    {
        return new Vector2 { };
    }

    public static Vector2 operator +(Vector2 a, Vector2 b)
    {
        return new Vector2 { X = a.X + b.X, Y = a.Y + b.Y };
    }

    public static Vector2 operator -(Vector2 a, Vector2 b)
    {
        return new Vector2 { X = a.X - b.X, Y = a.Y - b.Y };
    }

    public static Vector2 operator -(Vector2 a)
    {
        return new Vector2 { X = -a.X, Y = -a.Y };
    }

    public static Vector2 operator *(Vector2 a, float b)
    {
        return new Vector2 { X = a.X * b, Y = a.Y * b };
    }

    public static Vector2 operator /(Vector2 a, float b)
    {
        return new Vector2 { X = a.X / b, Y = a.Y / b };
    }

    public static Vector2 operator *(float b, Vector2 a)
    {
        return (a * b).Copy();
    }

    public static float Dot(Vector2 a, Vector2 b)
    {
        return a.X * b.X + a.Y * b.Y;
    }

    public float LengthSquared()
    {
        return Dot((this).Copy(), (this).Copy());
    }

    public float Length()
    {
        return Math.Sqrt(LengthSquared());
    }

    public void Normalize()
    {
        float n = Length();
        X /= n;
        Y /= n;
    }

    public static float Distance(Vector2 a, Vector2 b)
    {
        return (a - b).Length();
    }
}

class Vector3
{
    public static Vector3 Reflect(Vector3 v, Vector3 n)
    {
        return (v - n * (2 * Dot((v).Copy(), (n).Copy()))).Copy();
    }

    public float X = 0;
    public float Y = 0;
    public float Z = 0;

    public static Vector3 FromVector2(Vector2 xy, float z)
    {
        return new Vector3 { X = xy.X, Y = xy.Y, Z = z };
    }

    public Vector3 Copy()
    {
        return new Vector3 { X = X, Y = Y, Z = Z };
    }

    public void Set(Vector3 value)
    {
        X = value.X;
        Y = value.Y;
        Z = value.Z;
    }

    public static Vector3 Zero()
    {
        return new Vector3 { };
    }

    public static Vector3 Up()
    {
        return new Vector3 { X = 0, Y = 1, Z = 0 };
    }

    public static Vector3 Backward()
    {
        return new Vector3 { X = 0, Y = 0, Z = 1 };
    }

    public static Vector3 Forward()
    {
        return new Vector3 { X = 0, Y = 0, Z = -1 };
    }

    public static Vector3 operator +(Vector3 a, Vector3 b)
    {
        return new Vector3 { X = a.X + b.X, Y = a.Y + b.Y, Z = a.Z + b.Z };
    }

    public static Vector3 operator -(Vector3 a, Vector3 b)
    {
        return new Vector3 { X = a.X - b.X, Y = a.Y - b.Y, Z = a.Z - b.Z };
    }

    public static Vector3 operator -(Vector3 a)
    {
        return new Vector3 { X = -a.X, Y = -a.Y, Z = -a.Z };
    }

    public static Vector3 operator *(Vector3 a, float b)
    {
        return new Vector3 { X = a.X * b, Y = a.Y * b, Z = a.Z * b };
    }

    public static Vector3 operator /(Vector3 a, float b)
    {
        return new Vector3 { X = a.X / b, Y = a.Y / b, Z = a.Z / b };
    }

    public static Vector3 operator *(float b, Vector3 a)
    {
        return (a * b).Copy();
    }

    public static float Dot(Vector3 a, Vector3 b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    }

    public float LengthSquared()
    {
        return Dot((this).Copy(), (this).Copy());
    }

    public float Length()
    {
        return Math.Sqrt(LengthSquared());
    }

    public void Normalize()
    {
        float n = Length();
        X /= n;
        Y /= n;
        Z /= n;
    }

    public static float Distance(Vector3 a, Vector3 b)
    {
        return (a - b).Length();
    }

    public static Vector3 Cross(Vector3 a, Vector3 b)
    {
        return new Vector3 { X = a.Y * b.Z - a.Z * b.Y, Y = a.Z * b.X - a.X * b.Z, Z = a.X * b.Y - a.Y * b.X };
    }

    public static Vector3 TransformVector3Matrix(Vector3 v, Matrix m)
    {
        return new Vector3
        {
            X = v.X * m.M[(0)] + v.Y * m.M[(4)] + v.Z * m.M[(8)] + m.M[(12)],
            Y = v.X * m.M[(1)] + v.Y * m.M[(5)] + v.Z * m.M[(9)] + m.M[(13)],
            Z = v.X * m.M[(2)] + v.Y * m.M[(6)] + v.Z * m.M[(10)] + m.M[(14)],
        };
    }

    public static Vector3 TransformVector3Quaternion(Vector3 v, Quaternion q)
    {
        return (TransformVector3Matrix((v).Copy(), (Matrix.CreateFromQuaternion((q).Copy())).Copy())).Copy();
    }
}

class Vector4
{
    public static Vector4 Transform(Vector3 v, Matrix m)
    {
        return (TransformVector4Matrix((Vector4.FromVector3((v).Copy(), 1)).Copy(), (m).Copy())).Copy();
    }

    public static Vector4 TransformVector4Matrix(Vector4 v, Matrix m)
    {
        return new Vector4
        {
            X = v.X * m.M[(0)] + v.Y * m.M[(4)] + v.Z * m.M[(8)] + v.W * m.M[(12)],
            Y = v.X * m.M[(1)] + v.Y * m.M[(5)] + v.Z * m.M[(9)] + v.W * m.M[(13)],
            Z = v.X * m.M[(2)] + v.Y * m.M[(6)] + v.Z * m.M[(10)] + v.W * m.M[(14)],
            W = v.X * m.M[(3)] + v.Y * m.M[(7)] + v.Z * m.M[(11)] + v.W * m.M[(15)],
        };
    }

    public float X = 0;
    public float Y = 0;
    public float Z = 0;
    public float W = 0;

    public static Vector4 FromVector3(Vector3 xyz, float w)
    {
        return new Vector4 { X = xyz.X, Y = xyz.Y, Z = xyz.Z, W = w };
    }

    public Vector4 Copy()
    {
        return new Vector4 { X = X, Y = Y, Z = Z, W = W };
    }

    public void Set(Vector4 value)
    {
        X = value.X;
        Y = value.Y;
        Z = value.Z;
        W = value.W;
    }

    public static Vector4 Zero()
    {
        return new Vector4 { };
    }

    public static Vector4 operator +(Vector4 a, Vector4 b)
    {
        return new Vector4 { X = a.X + b.X, Y = a.Y + b.Y, Z = a.Z + b.Z, W = a.W + b.W };
    }

    public static Vector4 operator -(Vector4 a, Vector4 b)
    {
        return new Vector4 { X = a.X - b.X, Y = a.Y - b.Y, Z = a.Z - b.Z, W = a.W - b.W };
    }

    public static Vector4 operator -(Vector4 a)
    {
        return new Vector4 { X = -a.X, Y = -a.Y, Z = -a.Z, W = -a.W };
    }

    public static Vector4 operator *(Vector4 a, float b)
    {
        return new Vector4 { X = a.X * b, Y = a.Y * b, Z = a.Z * b, W = a.W * b };
    }

    public static Vector4 operator /(Vector4 a, float b)
    {
        return new Vector4 { X = a.X / b, Y = a.Y / b, Z = a.Z / b, W = a.W / b };
    }

    public static Vector4 operator *(float b, Vector4 a)
    {
        return (a * b).Copy();
    }

    public static float Dot(Vector4 a, Vector4 b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    }

    public float LengthSquared()
    {
        return Dot((this).Copy(), (this).Copy());
    }

    public float Length()
    {
        return Math.Sqrt(LengthSquared());
    }

    public void Normalize()
    {
        float n = Length();
        X /= n;
        Y /= n;
        Z /= n;
        W /= n;
    }

    public static float Distance(Vector4 a, Vector4 b)
    {
        return (a - b).Length();
    }
}

class Quaternion
{
    public void Normalize()
    {
        float n = Math.Sqrt(X * X + Y * Y + Z * Z + W * W);
        X /= n;
        Y /= n;
        Z /= n;
        W /= n;
    }

    public static Quaternion Concatenate(Quaternion a, Quaternion b)
    {
        return (b * a).Copy();
    }

    public float X = 0;
    public float Y = 0;
    public float Z = 0;
    public float W = 0;

    public Quaternion Copy()
    {
        return new Quaternion { X = X, Y = Y, Z = Z, W = W };
    }

    public static Quaternion Identity()
    {
        return new Quaternion { X = 0, Y = 0, Z = 0, W = 1 };
    }

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        return new Quaternion
        {
            X = a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
            Y = a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
            Z = a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W,
            W = a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z,
        };
    }

    public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
    {
        float s = Math.Sin(angle / 2);
        return new Quaternion { X = axis.X * s, Y = axis.Y * s, Z = axis.Z * s, W = Math.Cos(angle / 2) };
    }

    public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
    {
        float sr = Math.Sin(roll / 2);
        float cr = Math.Cos(roll / 2);
        float sp = Math.Sin(pitch / 2);
        float cp = Math.Cos(pitch / 2);
        float sy = Math.Sin(yaw / 2);
        float cy = Math.Cos(yaw / 2);
        return new Quaternion
        {
            X = cy * sp * cr + sy * cp * sr,
            Y = sy * cp * cr - cy * sp * sr,
            Z = cy * cp * sr - sy * sp * cr,
            W = cy * cp * cr + sy * sp * sr,
        };
    }

    public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
    {
        float sign = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W >= 0 ? 1 : -1;
        var q = new Quaternion
        {
            X = (1 - t) * a.X + sign * t * b.X,
            Y = (1 - t) * a.Y + sign * t * b.Y,
            Z = (1 - t) * a.Z + sign * t * b.Z,
            W = (1 - t) * a.W + sign * t * b.W,
        };
        float inv = 1 / Math.Sqrt(q.X * q.X + q.Y * q.Y + q.Z * q.Z + q.W * q.W);
        q.X *= inv;
        q.Y *= inv;
        q.Z *= inv;
        q.W *= inv;
        return (q).Copy();
    }
}

class Matrix
{
    public List<float> M = GtgArrays.Make(16, () => 0f);
    public Matrix Copy()
    {
        var m = new Matrix { };
        for (int i = 0; i < 16; i++)
            m.M[(i)] = M[(i)];
        return m;
    }

    public static Matrix Identity()
    {
        var m = new Matrix { };
        for (int i = 0; i < 4; i++)
            m.M[(i * 5)] = 1;
        return (m).Copy();
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        var m = new Matrix { };
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                for (int k = 0; k < 4; k++)
                    m.M[(y * 4 + x)] += a.M[(y * 4 + k)] * b.M[(k * 4 + x)];
        return (m).Copy();
    }

    public static Matrix CreateTranslationVector3(Vector3 p)
    {
        return (CreateTranslationfloatfloatfloat(p.X, p.Y, p.Z)).Copy();
    }

    public static Matrix CreateTranslationfloatfloatfloat(float x, float y, float z)
    {
        var m = (Identity()).Copy();
        m.M[(12)] = x;
        m.M[(13)] = y;
        m.M[(14)] = z;
        return (m).Copy();
    }

    public static Matrix CreateScalefloat(float s)
    {
        return (CreateScalefloatfloatfloat(s, s, s)).Copy();
    }

    public static Matrix CreateScalefloatfloatfloat(float x, float y, float z)
    {
        var m = (Identity()).Copy();
        m.M[(0)] = x;
        m.M[(5)] = y;
        m.M[(10)] = z;
        return (m).Copy();
    }

    public static Matrix CreateFromQuaternion(Quaternion q)
    {
        var m = (Identity()).Copy();
        float xx = q.X * q.X;
        float yy = q.Y * q.Y;
        float zz = q.Z * q.Z;
        float xy = q.X * q.Y;
        float xz = q.X * q.Z;
        float yz = q.Y * q.Z;
        float xw = q.X * q.W;
        float yw = q.Y * q.W;
        float zw = q.Z * q.W;
        m.M[(0)] = 1 - 2 * (yy + zz);
        m.M[(1)] = 2 * (xy + zw);
        m.M[(2)] = 2 * (xz - yw);
        m.M[(4)] = 2 * (xy - zw);
        m.M[(5)] = 1 - 2 * (xx + zz);
        m.M[(6)] = 2 * (yz + xw);
        m.M[(8)] = 2 * (xz + yw);
        m.M[(9)] = 2 * (yz - xw);
        m.M[(10)] = 1 - 2 * (xx + yy);
        return (m).Copy();
    }

    public static Matrix CreateFromYawPitchRoll(float y, float p, float r)
    {
        return (CreateFromQuaternion((Quaternion.CreateFromYawPitchRoll(y, p, r)).Copy())).Copy();
    }

    public static Matrix CreateFromAxisAngle(Vector3 axis, float angle)
    {
        return (CreateFromQuaternion((Quaternion.CreateFromAxisAngle((axis).Copy(), angle)).Copy())).Copy();
    }

    public static Matrix CreateLookAt(Vector3 eye, Vector3 target, Vector3 up)
    {
        Vector3 z = (eye - target).Copy();
        z.Normalize();
        Vector3 x = (Vector3.Cross((up).Copy(), (z).Copy())).Copy();
        x.Normalize();
        Vector3 y = (Vector3.Cross((z).Copy(), (x).Copy())).Copy();
        var m = (Identity()).Copy();
        m.M[(0)] = x.X;
        m.M[(1)] = y.X;
        m.M[(2)] = z.X;
        m.M[(4)] = x.Y;
        m.M[(5)] = y.Y;
        m.M[(6)] = z.Y;
        m.M[(8)] = x.Z;
        m.M[(9)] = y.Z;
        m.M[(10)] = z.Z;
        m.M[(12)] = -Vector3.Dot((x).Copy(), (eye).Copy());
        m.M[(13)] = -Vector3.Dot((y).Copy(), (eye).Copy());
        m.M[(14)] = -Vector3.Dot((z).Copy(), (eye).Copy());
        return (m).Copy();
    }

    public static Matrix CreatePerspectiveFieldOfView(float fov, float aspect, float near, float far)
    {
        var m = new Matrix { };
        float y = 1 / Math.Tan(fov / 2);
        m.M[(0)] = y / aspect;
        m.M[(5)] = y;
        m.M[(10)] = far / (near - far);
        m.M[(11)] = -1;
        m.M[(14)] = near * far / (near - far);
        return (m).Copy();
    }
}

class Color
{
    public int R = 0;
    public int G = 0;
    public int B = 0;
    public int A = 255;

    public Color Copy()
    {
        return new Color { R = R, G = G, B = B, A = A };
    }
}

class VertexPositionColor
{
    public Vector3 Position = new Vector3 { };
    public Color Color = new Color { };
    public static VertexPositionColor Make(Vector3 p = null, Color c = null)
    {
        return new VertexPositionColor
        {
            Position = (p == null ? new Vector3 { } : p.Copy()).Copy(),
            Color = (c == null ? new Color { } : c.Copy()).Copy(),
        };
    }
}

class VertexPositionNormalTexture
{
    public Vector3 Position = new Vector3 { };
    public Vector3 Normal = new Vector3 { };
    public Vector2 TextureCoordinate = new Vector2 { };
    public static VertexPositionNormalTexture Make(Vector3 p = null, Vector3 n = null, Vector2 uv = null)
    {
        return new VertexPositionNormalTexture
        {
            Position = (p == null ? new Vector3 { } : p.Copy()).Copy(),
            Normal = (n == null ? new Vector3 { } : n.Copy()).Copy(),
            TextureCoordinate = (uv == null ? new Vector2 { } : uv.Copy()).Copy(),
        };
    }
}
