using System;

namespace SCTUI
{
    /// <summary>
    /// Менеджер терминала, хранит текущие настройки и применяет их.
    /// </summary>
    internal static class TerminalManager
    {
        private static int _width;
        private static int _height;
        private static string? _title = string.Empty;
        private static short _fontSize;

        static TerminalManager()
        {
            _width = Console.WindowWidth;
            _height = Console.WindowHeight;
            _title = Console.Title;
            (_fontSize) = ConsoleFontHelper.GetCurrentFontInfo().FontSize;
        }

        public static void SetSize(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException("Размеры должны быть положительными.");

            if (Console.BufferWidth < width)
                Console.SetBufferSize(width, Console.BufferHeight);
            if (Console.BufferHeight < height)
                Console.SetBufferSize(Console.BufferWidth, height);

            Console.SetWindowSize(width, height);
            _width = width;
            _height = height;
        }

        public static void SetSize()
        {
            int maxWidth = Console.LargestWindowWidth;
            int maxHeight = Console.LargestWindowHeight;
            SetSize(maxWidth, maxHeight);
        }

        public static void SetWidth(int width)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина должна быть положительной.");

            if (Console.BufferWidth < width)
                Console.SetBufferSize(width, Console.BufferHeight);

            Console.SetWindowSize(width, Console.WindowHeight);
            _width = width;
        }

        public static void SetHeight(int height)
        {
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть положительной.");

            if (Console.BufferHeight < height)
                Console.SetBufferSize(Console.BufferWidth, height);

            Console.SetWindowSize(Console.WindowWidth, height);
            _height = height;
        }

        public static void SetTitle(string title)
        {
            if (title == null)
                throw new ArgumentNullException(nameof(title));

            Console.Title = title;
            _title = title;
        }

        public static void SetFontSize(short size)
        {
            ConsoleFontHelper.SetFontSize(size);
            _fontSize = size;
        }

        public static string GetTerminalInfo() =>
            $"Заголовок: \"{_title}\", Ширина: {_width}, Высота: {_height}, Размер шрифта: {_fontSize}";
    }
}