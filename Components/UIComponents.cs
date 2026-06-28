using System;
using System.Collections.Generic;

namespace SCTUI.Components;

/// <summary>
/// Базовый класс для всех UI-компонентов, поддерживающих гибкую ширину
/// и отрисовку с рамками. Содержит общий алгоритм рисования и позволяет
/// настраивать внешний вид через виртуальные методы.
/// </summary>
public abstract class UIComponent
{
    #region Поля и свойства

    private readonly string _componentName;
    private readonly int _width;
    private readonly int _height;
    private readonly int? _index;
    private readonly string? _text;

    /// <summary>Имя компонента (уникальный идентификатор).</summary>
    public string ComponentName => _componentName;
    /// <summary>Заданная ширина (может быть увеличена при IsFlexible).</summary>
    public int Width => _width;
    /// <summary>Заданная высота.</summary>
    public int Height => _height;
    /// <summary>Необязательный числовой индекс.</summary>
    public int? Index => _index;
    /// <summary>Текстовое содержимое компонента.</summary>
    public string? Text => _text;

    /// <summary>Позиция X на экране (задаётся перед вызовом Draw).</summary>
    public int X { get; set; }
    /// <summary>Позиция Y на экране.</summary>
    public int Y { get; set; }

    /// <summary>
    /// Определяет, может ли ширина компонента автоматически расширяться,
    /// чтобы вместить текст (минимальная ширина = длина текста + 2).
    /// </summary>
    public bool IsFlexible { get; set; } = true;

    #endregion

    #region Конструктор

    /// <summary>
    /// Создаёт новый компонент с указанными параметрами.
    /// </summary>
    /// <param name="name">Имя компонента (не может быть пустым).</param>
    /// <param name="width">Ширина (должна быть > 0).</param>
    /// <param name="height">Высота (должна быть > 0).</param>
    /// <param name="index">Необязательный индекс.</param>
    /// <param name="text">Необязательный текст.</param>
    /// <param name="isFlexible">Флаг гибкой ширины (по умолчанию true).</param>
    protected UIComponent(string name, int width, int height, int? index = null, string? text = null, bool isFlexible = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя компонента не может быть пустым", nameof(name));
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Размеры должны быть положительными");

        _componentName = name;
        _width = width;
        _height = height;
        _index = index;
        _text = text;
        IsFlexible = isFlexible;
    }

    #endregion

    #region Публичные методы (Describe, ToString, Draw)

    /// <summary>
    /// Возвращает строковое описание компонента с указанием типа, имени,
    /// размеров, индекса (если задан) и текста (если есть).
    /// </summary>
    public abstract string Describe();

    /// <summary>Переопределяет ToString() для вызова Describe().</summary>
    public override string ToString() => Describe();

    /// <summary>
    /// Основной метод отрисовки компонента. Реализует общий алгоритм:
    /// 1. Вычисляет итоговую ширину с учётом IsFlexible.
    /// 2. Если Height == 1 – рисует однострочную рамку.
    /// 3. Если Height меньше минимально допустимого – выбрасывает исключение.
    /// 4. Иначе рисует многострочную рамку с текстом, разбитым по строкам.
    /// </summary>
    public void Draw()
    {
        int contentWidth = Text?.Length ?? 0;
        int finalWidth = Width;
        if (IsFlexible)
        {
            int minWidth = contentWidth + 2;
            finalWidth = Math.Max(Width, minWidth);
        }

        if (Height == 1)
        {
            DrawSingleLine(finalWidth);
            return;
        }

        if (Height < GetMinMultiLineHeight())
        {
            throw new NotSupportedException(
                $"Высота {Height} не поддерживается для {GetType().Name}. " +
                $"Минимальная высота: {GetMinMultiLineHeight()}");
        }

        DrawMultiLine(finalWidth);
    }

    #endregion

    #region Методы отрисовки (виртуальные, могут быть переопределены)

    /// <summary>
    /// Рисует компонент в одну строку с левой и правой границей.
    /// Использует GetSingleLineLeftBorder() и GetSingleLineRightBorder().
    /// </summary>
    /// <param name="finalWidth">Итоговая ширина (с учётом гибкости).</param>
    protected virtual void DrawSingleLine(int finalWidth)
    {
        string left = GetSingleLineLeftBorder();
        string right = GetSingleLineRightBorder();
        string line = left + (Text ?? "").PadRight(finalWidth - 2) + right;
        if (line.Length > finalWidth) line = line.Substring(0, finalWidth);
        Console.SetCursorPosition(X, Y);
        Console.Write(line);
    }

    /// <summary>
    /// Рисует компонент с верхней и нижней границей, а также боковыми стенками.
    /// Текст разбивается на строки с помощью WrapText() и вставляется между стенками.
    /// </summary>
    /// <param name="finalWidth">Итоговая ширина.</param>
    protected virtual void DrawMultiLine(int finalWidth)
    {
        string topBorder = GetTopBorder(finalWidth);
        string bottomBorder = GetBottomBorder(finalWidth);
        string sideLeft = GetSideBorderLeft();
        string sideRight = GetSideBorderRight();

        Console.SetCursorPosition(X, Y);
        Console.Write(topBorder);

        int textRows = Height - 2;
        string[] lines = WrapText(Text ?? "", finalWidth - 2);

        for (int i = 0; i < textRows; i++)
        {
            string content = i < lines.Length ? lines[i] : "";
            content = content.PadRight(finalWidth - 2);
            if (content.Length > finalWidth - 2)
                content = content.Substring(0, finalWidth - 2);

            string row = sideLeft + content + sideRight;
            Console.SetCursorPosition(X, Y + 1 + i);
            Console.Write(row);
        }

        Console.SetCursorPosition(X, Y + Height - 1);
        Console.Write(bottomBorder);
    }

    #endregion

    #region Настройка символов границ (виртуальные)

    /// <summary>Левая граница для однострочного режима (по умолчанию "〚").</summary>
    protected virtual string GetSingleLineLeftBorder() => "〚";
    /// <summary>Правая граница для однострочного режима (по умолчанию "〛").</summary>
    protected virtual string GetSingleLineRightBorder() => "〛";
    /// <summary>Верхняя граница для многострочного режима (по умолчанию "╔═══╗").</summary>
    protected virtual string GetTopBorder(int width) => "╔" + new string('═', width - 2) + "╗";
    /// <summary>Нижняя граница (по умолчанию "╚═══╝").</summary>
    protected virtual string GetBottomBorder(int width) => "╚" + new string('═', width - 2) + "╝";
    /// <summary>Левая боковая стенка (по умолчанию "║").</summary>
    protected virtual string GetSideBorderLeft() => "║";
    /// <summary>Правая боковая стенка (по умолчанию "║").</summary>
    protected virtual string GetSideBorderRight() => "║";

    /// <summary>
    /// Минимальная допустимая высота для многострочного режима.
    /// По умолчанию 2 (одна строка текста между верхней и нижней границей).
    /// Наследники могут переопределить, например, для кнопок (не менее 3).
    /// </summary>
    protected virtual int GetMinMultiLineHeight() => 2;

    #endregion

    #region Вспомогательные методы

    /// <summary>
    /// Разбивает длинный текст на строки заданной максимальной ширины.
    /// Перенос выполняется строго по количеству символов (без учёта слов).
    /// </summary>
    /// <param name="text">Исходный текст.</param>
    /// <param name="maxWidth">Максимальная ширина строки (в символах).</param>
    /// <returns>Массив строк, каждая не длиннее maxWidth.</returns>
    protected string[] WrapText(string text, int maxWidth)
    {
        if (string.IsNullOrEmpty(text)) return Array.Empty<string>();
        var result = new List<string>();
        int start = 0;
        while (start < text.Length)
        {
            int length = Math.Min(maxWidth, text.Length - start);
            result.Add(text.Substring(start, length));
            start += length;
        }
        return result.ToArray();
    }

    #endregion
}