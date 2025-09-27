using System.Numerics;

namespace ERZ.Bezier
{
    public static class MathExtra
    {

        // stolen and unnessescary
        public static long Binom(long n, long k)
        {
            if (k > n) { return 0; }
            if (k > n - k) { k = n - k; }
            long c = 1;
            for (long i = 1; i <= k; i++)
            {
                c *= n--;
                c /= i;
            }
            return c;
        }

        // big dog: de casteljau
        // https://en.wikipedia.org/wiki/De_Casteljau%27s_algorithm
        //
        public static Vector2 Casteljau(Vector2[] controlPoints, float t)
        {
            int n = controlPoints.Length;
            Vector2[] temp = new Vector2[n];
            Array.Copy(controlPoints, temp, n);
            for (int i = 1; i < n; i++)
            {
                for (int j = 0; j < (n - i); j++)
                {
                    temp[j] = temp[j] * (1 - t) + temp[j + 1] * t;
                }
            }
            return temp[0];
        }
    }

}