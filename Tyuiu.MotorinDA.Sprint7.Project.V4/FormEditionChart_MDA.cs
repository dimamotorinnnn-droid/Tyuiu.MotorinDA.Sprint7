namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

internal sealed class FormEditionChart_MDA : Form
{
    private readonly int newEditions;
    private readonly int otherEditions;

    public FormEditionChart_MDA(int newEditions, int otherEditions)
    {
        this.newEditions = newEditions;
        this.otherEditions = otherEditions;
        Name = nameof(FormEditionChart_MDA);
        Text = "Диаграмма изданий";
        AccessibleName = $"Новые издания: {newEditions}. Остальные издания: {otherEditions}.";
        ClientSize = new Size(480, 210);
        MinimumSize = new Size(360, 215);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = SystemColors.Window;
        AutoScaleMode = AutoScaleMode.Font;
        DoubleBuffered = true;
        ResizeRedraw = true;
        ShowInTaskbar = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int maximum = Math.Max(newEditions, otherEditions);
        if (maximum == 0)
        {
            TextRenderer.DrawText(e.Graphics, "В каталоге пока нет книг.", Font, ClientRectangle,
                SystemColors.WindowText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        Color foreground = SystemColors.WindowText;
        int margin = Font.Height;
        int barHeight = Font.Height + 4;
        int labelWidth = TextRenderer.MeasureText(maximum.ToString(), Font).Width;
        int barWidth = Math.Max(0, ClientSize.Width - 3 * margin - labelWidth);

        using var newEditionBrush = new SolidBrush(Color.SteelBlue);
        using var otherEditionBrush = new SolidBrush(Color.DimGray);

        void DrawBar(string label, int count, int top, Brush brush)
        {
            TextRenderer.DrawText(e.Graphics, label, Font, new Point(margin, top), foreground);
            int barTop = top + barHeight + 4;
            int width = (int)Math.Round((double)count / maximum * barWidth);
            e.Graphics.FillRectangle(brush, margin, barTop, width, barHeight);
            TextRenderer.DrawText(e.Graphics, count.ToString(), Font,
                new Point(margin + width + margin / 2, barTop), foreground);
        }

        DrawBar("Новые издания", newEditions, ClientSize.Height / 6, newEditionBrush);
        DrawBar("Остальные издания", otherEditions, ClientSize.Height / 2, otherEditionBrush);
    }
}
