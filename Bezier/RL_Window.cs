using System.Diagnostics;
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ERZ.Bezier
{
    public class RL_Window
    {
        private int screenWidth = 1000;
        private int screenHeight = 1000;
        private readonly string title = "Bezier";
        private bool running = true;

        // Bezier
        private int bezierSections = 1000;
        private readonly List<Vector2> controlPoints = [];
        private Vector2[] bezierPoints;

        // fancy extra
        Color BackgroundColor = new(40, 40, 60, 255);
        private readonly RaylibExtra raylibExtra = new();
        Stopwatch sw = new();
        Slider slider = new Slider(new Vector2(200, 200), 200, 0, 1, true, 1f);
        readonly float PHI = (1f + MathF.Sqrt(5f))/2f;
        
        public RL_Window()
        {
            InitWindow(screenWidth, screenHeight, title);
            SetTargetFPS(120);
            Raylib.SetWindowState(ConfigFlags.ResizableWindow);
            bezierPoints = new Vector2[bezierSections];
        }


        // |--------------------------------------------------------|
        // |-----| Run |--------------------------------------------|
        // |--------------------------------------------------------|
        public void Run()
        {
            while (!WindowShouldClose() && running)
            {
                screenHeight = GetScreenHeight();
                screenWidth = GetScreenWidth();
                HandleKeyboard();
                HandleMouse();
                Draw();
            }
            Shutdown();
        }


        // |--------------------------------------------------------|
        // |-----| Draw |-------------------------------------------|
        // |--------------------------------------------------------|
        private void Draw()
        {
            BeginDrawing();
            ClearBackground(BackgroundColor);

            raylibExtra.DrawCenterTextV(new Vector2(screenWidth / 2, 150), "Bezier!", 150, new(32, 32, 52, 255), 10);
            raylibExtra.DrawCenterTextV(new Vector2(screenWidth / 2, 220), "with Labubu support", 40, new(35, 35, 55, 150), 5);
            raylibExtra.DrawCenterTextV(new Vector2(screenWidth / 2, 290), "frfr", 30, new(33,33,50, 190), 5);


            // -----Bezier-----
            // first: draw fancy extras
            foreach (Vector2 point in controlPoints)
            {
                DrawCircleLinesV(point, 10, Color.Green);
            }

            if (controlPoints.Count > 1)
            {
                for (int i = 1; i < controlPoints.Count; i++)
                {
                    DrawLineEx(controlPoints[i - 1], controlPoints[i], 2, Color.DarkBlue);
                }
            }

            // second: draw actual curve
            if (controlPoints.Count > 1)
            {
                int cursor = 0;

                sw.Restart();
                for (int t = 0; t < bezierSections; t++)
                {
                    float T = t / (float)bezierSections;
                    bezierPoints[cursor] = MathExtra.Casteljau(controlPoints.ToArray(), T);
                    cursor++;
                }
                Debug.WriteLine($"FPS: {GetFPS()}, Bezier-Caculation: {sw.Elapsed.TotalMilliseconds}, Count: {controlPoints.Count}");
                for (int i = 1; i < bezierPoints.Length; i++)
                {
                    DrawLineEx(bezierPoints[i - 1], bezierPoints[i], 2, Color.Gold);
                }
            }

            // dings
            Vector2[] v = [new(-1,0),new(0,-1),new(1,0),new(0,1)];
            Vector2 center = new(screenWidth-50,screenHeight-50);
            int size = screenWidth/2;
            float angle = 180;
            for (int i = 0; i < 12; i++)
            {
                float radius = size/MathF.Pow(PHI, i);
                center = center + (v[i%4]* (size/MathF.Pow(PHI, i+1)));
                DrawCircleSectorLines(center, radius, angle, angle+90, 50, Color.RayWhite);
                DrawCircleV(center, 3, Color.Red);
                angle += 90;
                if(angle >= 360) angle = 0;
                
            }
            // slider
            slider.Draw();

            EndDrawing();
        }


        // |--------------------------------------------------------|
        // |-----| Keybord and Mouse |------------------------------|
        // |--------------------------------------------------------|
        private void HandleKeyboard()
        {
            if (IsKeyPressed(KeyboardKey.Escape)) running = false;
        }


        private void HandleMouse()
        {
            bezierSections = (int)(slider.Update()*20);
            Console.WriteLine($"bezierSections: {bezierSections}");
            bezierPoints = new Vector2[bezierSections];

            if (IsMouseButtonPressed(MouseButton.Left))
            {
                controlPoints.Add(GetMousePosition());
            }
            if (IsMouseButtonPressed(MouseButton.Right))
            {
                controlPoints.Clear();
                bezierPoints = new Vector2[bezierSections];
            }
        }


        // |--------------------------------------------------------|
        // |-----| Shutdown |---------------------------------------|
        // |--------------------------------------------------------|
        private void Shutdown()
        {
            CloseWindow();
        }
    }
}
