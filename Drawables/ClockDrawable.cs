using Font = Microsoft.Maui.Graphics.Font;

namespace Clock;

public class ClockDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        DateTime curTime = DateTime.Now;
        var clockCenterPoint = new PointF(200, 200);
        var clockRadius = 100;

        canvas.StrokeColor = Colors.Green;
        canvas.StrokeSize = 6;

        canvas.DrawCircle(clockCenterPoint, clockRadius+40);
        
        canvas.FontColor = Colors.Green;
        canvas.FontSize = 24;
        canvas.Font = Font.DefaultBold;

        for (int hour = 1; hour < 13; hour++)
        {
            double angle = (hour * 30 - 90) * Math.PI / 180;

           
            var numberRadius = clockRadius + 10; 
            var x = 180 + numberRadius * Math.Cos(angle);
            var y = 180 + numberRadius * Math.Sin(angle);
            
            canvas.DrawString(hour.ToString(), (float)x, (float)y, 40, 40, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        canvas.StrokeSize = 5;
        for (int dot = 0; dot < 12; dot++)
        {
            double angle = (dot * 30 - 90) * Math.PI / 180;

            var dotRadius = clockRadius + 38;
            var x = 200 + dotRadius * Math.Cos(angle);
            var y = 200 + dotRadius * Math.Sin(angle);

            var x2 = 200 + (dotRadius-8) * Math.Cos(angle);
            var y2 = 200 + (dotRadius-8) * Math.Sin(angle);

            canvas.DrawLine((float)x, (float)y, (float)x2, (float)y2);
            //canvas.DrawCircle((float)x, (float)y, 0.1f);
        }

        canvas.StrokeSize = 4;
        for (int dot = 0; dot < 60; dot++)
        {
            double angle = (dot * 6 - 90) * Math.PI / 180;

            var dotRadius = clockRadius + 38;
            var x = 200 + dotRadius * Math.Cos(angle);
            var y = 200 + dotRadius * Math.Sin(angle);

            var x2 = 200 + (dotRadius - 6) * Math.Cos(angle);
            var y2 = 200 + (dotRadius - 6) * Math.Sin(angle);

            canvas.DrawLine((float)x, (float)y, (float)x2, (float)y2);
            //canvas.DrawCircle((float)x, (float)y, 0.1f);
        }

        canvas.FillColor = Colors.Green;
        canvas.FillCircle(clockCenterPoint, 6);

        canvas.StrokeSize = 4;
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
