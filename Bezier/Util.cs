using System.Diagnostics;
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ERZ.Bezier
{
    public static class Util
    {
        public static readonly Color BlueSpace = new(40, 40, 60);
        public static readonly Color BlueColumbia = new(200, 240, 255);
        public static readonly Color PinkBatten = new(160, 115, 130);
        public static readonly Color OrangePeel = new(255, 160, 30);
        public static readonly Color GreenReseda = new(110, 110, 80);
        public static readonly Color GreenPoly = new(50, 80, 50);
    }

    public class Slider
    {
        Vector2 pos;
        float length, min, max, value;
        bool drawValue;
        private bool isSelected = false;

        Vector2 size;
        Vector2 origin;
        float knobOffset;
        Rectangle rec;
        static readonly Color backgroundDark = new(0, 0, 0, 100);
        static readonly Color backgroundBright = new(255, 255, 255, 40);

        public Slider(Vector2 pos, float length, float min, float max, bool drawValue, float defaultValue)
        {
            this.pos = pos;
            this.length = length;
            this.min = min;
            this.max = max;
            this.value = defaultValue;
            this.drawValue = drawValue;
            size = new(length / 10, length);

            rec = new(pos, length / 10, length / 10);
            origin = new(rec.Width / 2, rec.Height / 2);
            knobOffset = length / 10f;
            rec.X = rec.X + knobOffset;
            rec.Y = rec.Y + knobOffset / 2f;

        }

        public void Draw()
        {
            // background, skala, slider
            DrawRectangleV(pos, size + new Vector2(20, 20), backgroundDark);

            DrawRectangleV(pos + new Vector2(10, 10), size, backgroundDark);

            DrawRectanglePro(rec, origin, 45f, backgroundBright);

            
        }

        public float Update()
        {
            Vector2 mousePos = GetMousePosition();
            bool inDistance = Vector2.Distance(rec.Position, mousePos) < length / 10f;
            if (inDistance) DrawRectanglePro(rec, origin, 45f, new(255, 255, 255, 200));
            if (IsMouseButtonPressed(MouseButton.Middle) && inDistance)
            {
                isSelected = true;
            }
            if (IsMouseButtonReleased(MouseButton.Middle)) isSelected = false;
            if (isSelected)
            {
                rec.Y = mousePos.Y;
                if (rec.Y < pos.Y + knobOffset / 2f) rec.Y = pos.Y + knobOffset / 2f;
                if (rec.Y > (pos.Y + length + knobOffset / 2f)) rec.Y = (pos.Y + length + knobOffset / 2f);

                value = 1+((pos.Y - rec.Y+knobOffset/2)/length);
            }
            Console.WriteLine(value);
            return value;
        }

    }
}