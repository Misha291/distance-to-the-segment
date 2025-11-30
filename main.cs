using System;

namespace DistanceTask
{
    public static class DistanceTask
    {
        public static double GetDistanceToSegment(double ax, double ay, double bx, double by, double x, double y)
        {
            var dx = bx - ax;
            var dy = by - ay;

            var px = x - ax;
            var py = y - ay;

            var len2 = dx * dx + dy * dy; // квадрат длины отрезка
            if (len2 == 0) // A == B, отрезок вырожден в точку
                return Math.Sqrt(px * px + py * py);

            var t = (px * dx + py * dy) / len2;

            if (t < 0) t = 0;     // проекция вне отрезка слева
            else if (t > 1) t = 1; // проекция вне отрезка справа

            var nearestX = ax + t * dx;
            var nearestY = ay + t * dy;

            var distX = x - nearestX;
            var distY = y - nearestY;

            return Math.Sqrt(distX * distX + distY * distY);
        }
    }
}
