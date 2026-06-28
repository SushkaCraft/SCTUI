namespace SCTUI.Components;

public class TextBox : UIComponent
{
    public TextBox(string name, int width, int height, int? index = null, string? text = null, bool isFlexible = true)
        : base(name, width, height, index, text, isFlexible) { }

    public override string Describe()
    {
        string result = $"Текстовое поле '{ComponentName}' [{Width}x{Height}]";
        if (Index.HasValue) result += $", индекс: {Index.Value}";
        if (!string.IsNullOrEmpty(Text)) result += $", текст: '{Text}'";
        return result;
    }
}