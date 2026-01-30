using System.Numerics;
using Raylib_cs;

public class Program
{
    public static void Main(string[] args)
    {
        Game game = new();

        Raylib.InitWindow(1024, 1024, "Hello world!");
        while (!Raylib.WindowShouldClose())
        {

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            if (Raylib.IsMouseButtonDown(MouseButton.Left))
                game.AddForce(Raylib.GetMousePosition(), 256f, 200);
            else if (Raylib.IsMouseButtonDown(MouseButton.Right))
                game.AddForce(Raylib.GetMousePosition(), 256f, -200);

            game.Update();

            for (int y = 0; y < Game.PER_SIDE; y++)
            {
                for (int x = 1; x < Game.PER_SIDE; x++)
                {
                    Vector2 pos1 = game[x - 1, y].pos;
                    Vector2 pos2 = game[x, y].pos;

                    float t = game.GetStretchNorm(pos1, pos2);
                    Color col = new Color(0f, t, 1f - t);
                    Raylib.DrawLineEx(pos1, pos2, 2f, col);
                    // Raylib.DrawLineV(pos1, pos2, col);
                }
            }

            for (int x = 0; x < Game.PER_SIDE; x++)
            {
                for (int y = 1; y < Game.PER_SIDE; y++)
                {
                    Vector2 pos1 = game[x, y - 1].pos;
                    Vector2 pos2 = game[x, y].pos;
                    float t = game.GetStretchNorm(pos1, pos2);
                    Color col = new Color(0f, t, 1f - t);
                    // Raylib.DrawLineV(pos1, pos2, col);
                    Raylib.DrawLineEx(pos1, pos2, 2f, col);
                }
            }
            for (int y = 0; y < Game.PER_SIDE; y++)
            {
                for (int x = 0; x < Game.PER_SIDE; x++)
                {
                    Vector2 pos = game[x, y].pos;
                    Raylib.DrawCircleV(pos, 2f, Color.SkyBlue);
                    // Raylib.DrawLineV(pos1, pos2, col);
                }
            }
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
