namespace ZooBattle.ConsoleUI;

/// <summary>Một mục trong menu. <see cref="Id"/> là giá trị trả về khi mục được chọn.</summary>
internal sealed class MenuItem
{
    public MenuItem(string id, string label, char? hotkey = null, bool isCancel = false, ConsoleColor? color = null)
    {
        Id = id;
        Label = label;
        Hotkey = hotkey.HasValue ? char.ToUpperInvariant(hotkey.Value) : null;
        IsCancel = isCancel;
        Color = color;
    }

    public string Id { get; }
    public string Label { get; }
    public char? Hotkey { get; }

    /// <summary>Mục được chọn khi người chơi nhấn Esc.</summary>
    public bool IsCancel { get; }

    public ConsoleColor? Color { get; }

    public string DisplayText => Hotkey.HasValue ? $"[{Hotkey}] {Label}" : Label;
}

/// <summary>
/// Menu điều khiển bằng bàn phím: ↑/↓ để di chuyển, Enter để chọn, phím tắt để chọn nhanh.
/// Menu tự vẽ lại tại chỗ và tự xóa khi chọn xong. Khi đầu vào bị chuyển hướng (pipe/file)
/// sẽ tự chuyển sang chế độ nhập số/phím tắt bằng dòng lệnh để vẫn chạy được trong kiểm thử.
/// </summary>
internal static class ArrowMenu
{
    private sealed record Line(string Text, ConsoleColor Color, bool Highlight);

    public static string Show(
        string? header,
        IReadOnlyList<MenuItem> items,
        Func<int, IReadOnlyList<string>>? details = null,
        int start = 0)
    {
        if (items.Count == 0) throw new ArgumentException("Menu phải có ít nhất 1 mục.", nameof(items));
        if (Console.IsInputRedirected) return ShowPlain(header, items);

        const string footer = "↑/↓ di chuyển · Enter chọn · phím tắt trong [ ]";
        int selected = Math.Clamp(start, 0, items.Count - 1);
        int maxDetail = details == null ? 0 : Enumerable.Range(0, items.Count).Max(i => details(i).Count);

        List<Line> Build()
        {
            var lines = new List<Line>();
            if (header != null) lines.Add(new Line(header, ConsoleColor.Cyan, false));
            for (int i = 0; i < items.Count; i++)
            {
                bool on = i == selected;
                lines.Add(new Line((on ? " ▶ " : "   ") + items[i].DisplayText, items[i].Color ?? ConsoleColor.Gray, on));
            }
            if (details != null)
            {
                IReadOnlyList<string> d = details(selected);
                for (int i = 0; i < maxDetail; i++)
                    lines.Add(new Line(i < d.Count ? "   " + d[i] : "", ConsoleColor.Yellow, false));
            }
            lines.Add(new Line(footer, ConsoleColor.DarkGray, false));
            return lines;
        }

        int count = Build().Count;
        int top = Reserve(count);
        SetCursorVisible(false);
        try
        {
            while (true)
            {
                Draw(top, Build());
                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selected = (selected - 1 + items.Count) % items.Count;
                        continue;
                    case ConsoleKey.DownArrow:
                        selected = (selected + 1) % items.Count;
                        continue;
                    case ConsoleKey.Home:
                        selected = 0;
                        continue;
                    case ConsoleKey.End:
                        selected = items.Count - 1;
                        continue;
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        return items[selected].Id;
                    case ConsoleKey.Escape:
                        MenuItem? cancel = items.FirstOrDefault(i => i.IsCancel);
                        if (cancel != null) return cancel.Id;
                        continue;
                }

                char c = char.ToUpperInvariant(key.KeyChar);
                MenuItem? hit = items.FirstOrDefault(i => i.Hotkey == c);
                if (hit != null) return hit.Id;
            }
        }
        finally
        {
            Clear(top, count);
            SetCursorVisible(true);
        }
    }

    // ---------- vẽ ----------

    /// <summary>Chừa sẵn vùng hiển thị (cuộn màn hình nếu cần) và trả về dòng bắt đầu của menu.</summary>
    private static int Reserve(int lines)
    {
        for (int i = 0; i < lines; i++) Console.WriteLine();
        int top = Math.Max(0, Console.CursorTop - lines);
        Console.SetCursorPosition(0, top);
        return top;
    }

    private static void Draw(int top, IReadOnlyList<Line> lines)
    {
        int width = Math.Max(10, Console.WindowWidth - 1);
        int limit = Math.Min(lines.Count, Console.BufferHeight - top);
        for (int i = 0; i < limit; i++)
        {
            Line line = lines[i];
            string text = line.Text.Length > width ? line.Text[..width] : line.Text;
            Console.SetCursorPosition(0, top + i);
            if (line.Highlight)
            {
                Console.BackgroundColor = ConsoleColor.DarkCyan;
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = line.Color;
            }
            Console.Write(text.PadRight(width));
            Console.ResetColor();
        }
    }

    private static void Clear(int top, int lines)
    {
        int width = Math.Max(10, Console.WindowWidth - 1);
        int limit = Math.Min(lines, Console.BufferHeight - top);
        for (int i = 0; i < limit; i++)
        {
            Console.SetCursorPosition(0, top + i);
            Console.Write(new string(' ', width));
        }
        Console.SetCursorPosition(0, top);
    }

    private static void SetCursorVisible(bool visible)
    {
        try { Console.CursorVisible = visible; }
        catch (Exception ex) when (ex is IOException or PlatformNotSupportedException) { /* terminal không hỗ trợ */ }
    }

    // ---------- chế độ dự phòng khi đầu vào bị chuyển hướng ----------

    private static string ShowPlain(string? header, IReadOnlyList<MenuItem> items)
    {
        if (header != null) Console.WriteLine(header);
        for (int i = 0; i < items.Count; i++) Console.WriteLine($"{i + 1}. {items[i].DisplayText}");
        Console.Write("Chọn (số hoặc phím tắt): ");

        while (true)
        {
            string text = (Console.ReadLine() ?? throw new EndOfStreamException("Đầu vào đã kết thúc.")).Trim();
            if (int.TryParse(text, out int n) && n >= 1 && n <= items.Count) return items[n - 1].Id;
            if (text.Length == 1)
            {
                char c = char.ToUpperInvariant(text[0]);
                MenuItem? hit = items.FirstOrDefault(i => i.Hotkey == c);
                if (hit != null) return hit.Id;
            }
            Console.Write("Không hợp lệ, chọn lại: ");
        }
    }
}
