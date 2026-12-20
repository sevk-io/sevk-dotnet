namespace Sevk.Types;

public class Template
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public ContentStyle Style { get; set; } = ContentStyle.Markup;
    public string ProjectId { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

}

public class CreateTemplateRequest
{
    public CreateTemplateRequest()
    {
    }

    public CreateTemplateRequest(string title, string content)
    {
        Title = title;
        Content = content;
    }

    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public ContentStyle? Style { get; set; }
}

public class UpdateTemplateRequest
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public ContentStyle? Style { get; set; }
}

public class DuplicateTemplateRequest
{
    public string? Title { get; set; }
}
