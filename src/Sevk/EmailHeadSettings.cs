using System.Collections.Generic;

namespace Sevk.Markup;

public class EmailHeadSettings
{
    public string Title { get; set; } = "";
    public string PreviewText { get; set; } = "";
    public string Styles { get; set; } = "";
    public List<FontConfig> Fonts { get; set; } = new();
    public string Lang { get; set; } = "";
    public string Dir { get; set; } = "";
}
