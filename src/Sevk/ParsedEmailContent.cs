namespace Sevk.Markup;

public class ParsedEmailContent
{
    public string Body { get; set; } = "";
    public EmailHeadSettings HeadSettings { get; set; } = new();
}
