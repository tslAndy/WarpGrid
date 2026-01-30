using System.Numerics;
using Raylib_cs;

public class Game
{
    public const int SIZE = 1024;
    public const int PER_SIDE = 64;

    private const float TARGET_DIFF = SIZE / (float)(PER_SIDE - 1);
    private const float STIFF = 100f;
    private const float DAMP = 0.98f;

    private Point[,] points = new Point[PER_SIDE, PER_SIDE];

    public Game()
    {
        for (int y = 0; y < PER_SIDE; y++)
        {
            for (int x = 0; x < PER_SIDE; x++)
            {
                points[y, x].pos = new Vector2(x * TARGET_DIFF, y * TARGET_DIFF);
            }
        }
    }

    public void AddForce(Vector2 forcePos, float r, float mass)
    {
        float dt = Raylib.GetFrameTime();
        for (int y = 0; y < PER_SIDE; y++)
        {
            for (int x = 0; x < PER_SIDE; x++)
            {
                Point point = this[x, y];
                Vector2 delta = forcePos - point.pos;
                float dist = delta.Length();

                if (dist > r || dist < 1f)
                    continue;

                point.vel += delta * mass / dist * dt;
                this[x, y] = point;
            }
        }
    }

    public float GetStretchNorm(Vector2 a, Vector2 b)
    {
        float dist = Vector2.Distance(a, b);
        float norm = dist / TARGET_DIFF;
        norm = Math.Max(0f, norm - 1f);
        norm = Math.Min(norm, 1f);
        return norm;
    }

    public void Update()
    {
        for (int y = 0; y < PER_SIDE; y++)
            for (int x = 1; x < PER_SIDE; x++)
                UpdateString(x - 1, y, x, y);

        for (int y = 1; y < PER_SIDE; y++)
            for (int x = 0; x < PER_SIDE; x++)
                UpdateString(x, y - 1, x, y);

        for (int x = 0; x < PER_SIDE; x++)
        {
            this[x, 0].vel = Vector2.Zero;
            this[x, PER_SIDE - 1].vel = Vector2.Zero;
        }

        for (int y = 0; y < PER_SIDE; y++)
        {
            this[0, y].vel = Vector2.Zero;
            this[PER_SIDE - 1, y].vel = Vector2.Zero;
        }

        float dt = Raylib.GetFrameTime();
        for (int y = 1; y < PER_SIDE - 1; y++)
        {
            for (int x = 1; x < PER_SIDE - 1; x++)
            {
                Point point = this[x, y];
                point.vel += point.acc * dt;
                point.vel *= 1f - (1f - DAMP) * dt;
                point.pos += point.vel * dt;
                point.acc = Vector2.Zero;
                this[x, y] = point;
            }
        }
    }

    private void UpdateString(int x1, int y1, int x2, int y2)
    {
        Point a = this[x1, y1];
        Point b = this[x2, y2];

        Vector2 delta = b.pos - a.pos;
        float dist = delta.LengthSquared();
        if (dist < TARGET_DIFF * TARGET_DIFF)
            return;

        dist = MathF.Sqrt(dist);
        delta /= dist;

        Vector2 force =
            delta * (dist - TARGET_DIFF) * STIFF + (b.vel - a.vel) * DAMP;

        this[x1, y1].acc += force;
        this[x2, y2].acc -= force;
    }

    public ref Point this[int x, int y] => ref points[y, x];

    public struct Point
    {
        public Vector2 pos, vel, acc;
    }
}
