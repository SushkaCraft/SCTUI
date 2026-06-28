namespace SCTUI.Components;

public class Button : UIComponent
{
    public Button(string name, int width, int height, int? index = null, string? text = null, bool isFlexible = true)
        : base(name, width, height, index, text, isFlexible) { }

    public override string Describe()
    {
        string result = $"Кнопка '{ComponentName}' [{Width}x{Height}]";
        if (Index.HasValue) result += $", индекс: {Index.Value}";
        if (!string.IsNullOrEmpty(Text)) result += $", текст: '{Text}'";
        return result;
    }

    protected override int GetMinMultiLineHeight() => 3;
}