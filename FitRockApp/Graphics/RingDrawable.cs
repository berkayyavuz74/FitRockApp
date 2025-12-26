using Microsoft.Maui.Graphics;

namespace FitRockApp.Graphics;

public class RingDrawable : IDrawable
{
    public float Progress { get; set; } = 0.5f; // 0..1
    public string Title { get; set; } = "";
    public string ValueText { get; set; } = "";

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var w = dirtyRect.Width;
        var h = dirtyRect.Height;

        var size = Math.Min(w, h);
        var stroke = size * 0.10f;

        var centerX = dirtyRect.Center.X;
        var centerY = dirtyRect.Center.Y;

        var radius = (size / 2f) - stroke;

        // Arka halka
        canvas.StrokeColor = Colors.LightGray;
        canvas.StrokeSize = stroke;
        canvas.DrawCircle(centerX, centerY, radius);

        // İlerleme halkası
        canvas.StrokeColor = Colors.MediumPurple;
        canvas.StrokeSize = stroke;
        canvas.StrokeLineCap = LineCap.Round;

        // -90 derece: yukarıdan başlat
        var startAngle = -90f;
        var sweepAngle = 360f * Math.Clamp(Progress, 0f, 1f);

        canvas.DrawArc(
            centerX - radius, centerY - radius,
            radius * 2, radius * 2,
            startAngle, sweepAngle,
            false, false
        );

        // Yazılar
        canvas.FontColor = Colors.Black;

        canvas.FontSize = size * 0.12f;
        canvas.DrawString(
            Title,
            dirtyRect,
            HorizontalAlignment.Center,
            VerticalAlignment.Center
        );


        var valueRect = new RectF(
            dirtyRect.X,
            dirtyRect.Y + (size * 0.18f),
            dirtyRect.Width,
            dirtyRect.Height);

        canvas.FontSize = size * 0.16f;
        canvas.DrawString(
    ValueText,
    valueRect,
    HorizontalAlignment.Center,
    VerticalAlignment.Center
);
        ;
    }
}
