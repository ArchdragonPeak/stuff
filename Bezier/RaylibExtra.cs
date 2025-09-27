using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ERZ.Bezier
{

    public class RaylibExtra
    {
        public void DrawCenterTextV(Vector2 centerPos, String text, int fontSize, Color color, int spacing)
        {
            int width = (int) MeasureTextEx(GetFontDefault(), text, (float) fontSize, (float) spacing).X;
            centerPos.X = centerPos.X - (width / 2f);
            centerPos.Y -= (fontSize / 2f);
            DrawTextEx(GetFontDefault(), text, centerPos, fontSize, spacing, color);
        }
    }

}