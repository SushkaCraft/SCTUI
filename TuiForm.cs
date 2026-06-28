using System;
using System.Text;
using System.Collections.Generic;

using SCTUI.Components;

namespace SCTUI
{
    /// <summary>
    /// Базовый класс для TUI-форм. Предоставляет методы управления терминалом.
    /// </summary>
    public abstract class TuiForm
    {
        private int _width;
        private int _height;
        private string? _title;
        private short _fontSize;

        protected List<UIComponent> _components { get; } = new List<UIComponent>();

        public void AddComponent(UIComponent component) => _components.Add(component);

        public void Render()
        {
            Console.Clear();
            foreach (var component in _components)
            {
                if (component is Button btn)
                    btn.Draw();
                if (component is TextBox tb)
                    tb.Draw();
            }
            Console.WriteLine("Все элементы отрисованы!");
        }

        /// <summary>
        /// Установить размер окна терминала.
        /// </summary>
        public void SetTerminalSize(int width, int height)
        {
            TerminalManager.SetSize(width, height);
            _width = width;
            _height = height;
        }

        /// <summary>
        /// Установить максимальный размер окна терминала.
        /// </summary>
        public void SetTerminalSize() =>
            TerminalManager.SetSize();

        /// <summary>
        /// Установить заголовок окна терминала.
        /// </summary>
        public void SetTerminalTitle(string title)
        {
            TerminalManager.SetTitle(title);
            _title = title;
        }

        /// <summary>
        /// Установить размер шрифта в терминале (высота в пикселях).
        /// </summary>
        public void SetTerminalTextSize(int size = 18)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Размер шрифта должен быть больше нуля.");

            short s = Convert.ToInt16(size);
            TerminalManager.SetFontSize(s);
            _fontSize = s;
        }

        /// <summary>
        /// Получить строку с текущими настройками терминала.
        /// </summary>
        public string GetTerminalInfo() => $"Заголовок: \"{_title}\", Ширина: {_width}, Высота: {_height}, Размер шрифта: {_fontSize}";

        /// <summary>
        /// Получить строку с имеющимися компонентами UI.
        /// </summary>
        public string GetComponentsInfo()
        {
            if (_components.Count == 0)
                return "Компоненты отсутствуют";

            var sb = new StringBuilder();
            sb.AppendLine("Список компонентов:");

            for (int i = 0; i < _components.Count; i++)
            {
                sb.AppendLine($"[{i}] {_components[i].GetType().Name}");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Получить строку с информацией о SCTUI.
        /// </summary>
        public string GetFrameworkInfo() =>
            $"Developer: Sushka-Craft-Games\n" +
            $"Name: SCTUI\n" +
            $"Version: v0.0.1";
    }
}