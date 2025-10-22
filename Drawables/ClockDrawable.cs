using Microsoft.Maui.Graphics;
using Font = Microsoft.Maui.Graphics.Font;

namespace Clock;

public class ClockDrawable : IDrawable
{
    
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        int clockRadius = (int)(MathF.Min(dirtyRect.Height, dirtyRect.Width) * 0.25);
        
        DateTime curTime = DateTime.Now;
        var clockCenterPoint = new PointF(clockRadius * 2, clockRadius * 2);

        canvas.StrokeColor = Colors.Green;
        canvas.StrokeSize = (int) (clockRadius * 0.06);

        canvas.DrawCircle(clockCenterPoint, clockRadius+(0.4 * clockRadius));
        
        canvas.FontColor = Colors.Green;
        canvas.FontSize = clockRadius * 0.25f;
        canvas.Font = Font.DefaultBold;

        for (int hour = 1; hour < 13; hour++)
        {
            double angle = (hour * 30 - 90) * Math.PI / 180;

            var numberRadius = clockRadius * 1.1f; 
            var x = (clockRadius * 1.8f) + numberRadius * Math.Cos(angle);
            var y = (clockRadius * 1.8f) + numberRadius * Math.Sin(angle);
            
            canvas.DrawString(hour.ToString(), (float)x, (float)y, clockRadius*0.4f, clockRadius * 0.4f, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        canvas.StrokeSize = (int)(clockRadius * 0.05);
        for (int dot = 0; dot < 12; dot++)
        {
            double angle = (dot * 30 - 90) * Math.PI / 180;

            var dotRadius = clockRadius * 1.38;
            var x = clockRadius * 2 + dotRadius * Math.Cos(angle);
            var y = clockRadius * 2 + dotRadius * Math.Sin(angle);

            var x2 = clockRadius * 2 + (dotRadius - clockRadius * 0.08) * Math.Cos(angle);
            var y2 = clockRadius * 2 + (dotRadius - clockRadius * 0.08) * Math.Sin(angle);

            canvas.DrawLine((float)x, (float)y, (float)x2, (float)y2);
            //canvas.DrawCircle((float)x, (float)y, 0.1f);
        }

        canvas.StrokeSize = (int)(clockRadius * 0.04);
        for (int dot = 0; dot < 60; dot++)
        {
            double angle = (dot * 6 - 90) * Math.PI / 180;

            var dotRadius = clockRadius * 1.38;
            var x = clockRadius * 2 + dotRadius * Math.Cos(angle);
            var y = clockRadius * 2 + dotRadius * Math.Sin(angle);

            var x2 = clockRadius * 2 + (dotRadius - clockRadius*0.06) * Math.Cos(angle);
            var y2 = clockRadius * 2 + (dotRadius - clockRadius * 0.06) * Math.Sin(angle);

            canvas.DrawLine((float)x, (float)y, (float)x2, (float)y2);
            //canvas.DrawCircle((float)x, (float)y, 0.1f);
        }

        canvas.FillColor = Colors.Green;
        canvas.FillCircle(clockCenterPoint, (int)(clockRadius * 0.06));

        canvas.StrokeSize = (int)(clockRadius * 0.04);
        var hourPoint = GetHourHand(curTime, clockRadius, clockCenterPoint);
        canvas.DrawLine(clockCenterPoint, hourPoint);

        var minutePoint = GetMinuteHand(curTime, clockRadius, clockCenterPoint);
        canvas.DrawLine(clockCenterPoint, minutePoint);

        var secondPoint = GetSecondHand(curTime, clockRadius, clockCenterPoint);
        canvas.DrawLine(clockCenterPoint, secondPoint);

    }
    internal static PointF GetHourHand(DateTime curTime, int radius, PointF center)
    {

        int currentHour = curTime.Hour;

        if (currentHour > 12)
            currentHour -= 12;

        var angleDegrees = (currentHour * 360) / 12;
        var angle = (Math.PI / 180.0) * angleDegrees;

        var hourShorter = radius * .6;
        PointF outerPoint = new((float)(hourShorter * Math.Sin(angle)) + center.X, (float)(-hourShorter * Math.Cos(angle)) + center.Y);

        return outerPoint;
    }

    internal static PointF GetMinuteHand(DateTime curTime, int radius, PointF center)
    {

        int currentMin = curTime.Minute;

        var angleDegrees = (currentMin * 360) / 60;
        var angle = (Math.PI / 180.0) * angleDegrees;
        var minShorter = radius * .9;
        PointF outerPoint = new((float)(minShorter * Math.Sin(angle)) + center.X, (float)(-minShorter * Math.Cos(angle)) + center.Y);

        return outerPoint;
    }

    internal static PointF GetSecondHand(DateTime curTime, int radius, PointF center)
    {

        int currentSecond = curTime.Second;

        var angleDegrees = (currentSecond * 360) / 60;
        var angle = (Math.PI / 180.0) * angleDegrees;

        PointF outerPoint = new((float)(radius * Math.Sin(angle) + center.X), (float)(-radius * Math.Cos(angle)) + center.Y);

        return outerPoint;
    }
}
