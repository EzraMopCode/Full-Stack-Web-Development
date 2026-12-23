using System.Net;

namespace AddisEats.Api.Notifications;

// A template is content, not code. Values arrive formatted.
// Every value entering HTML is encoded at substitution time;
// the text body strips tags instead of encoding them.
public class TemplateRenderer
{
    private readonly IWebHostEnvironment _env;
    public TemplateRenderer(IWebHostEnvironment env) => _env = env;

    public (string Html, string Text) Render(
        string name, string culture,
        IReadOnlyDictionary<string, string> values)
    {
        var html = File.ReadAllText(Path.Combine(
            _env.ContentRootPath, "Templates",
            $"{name}.{culture}.html"));
        var text = File.ReadAllText(Path.Combine(
            _env.ContentRootPath, "Templates",
            $"{name}.{culture}.txt"));
        foreach (var (key, value) in values)
        {
            html = html.Replace("{{" + key + "}}",
                                WebUtility.HtmlEncode(value));
            text = text.Replace("{{" + key + "}}", StripTags(value));
        }
        return (html, text);
    }

    private static string StripTags(string value)
    {
        var result = new System.Text.StringBuilder();
        var inTag = false;
        foreach (var c in value)
        {
            if (c == '<') inTag = true;
            else if (c == '>') inTag = false;
            else if (!inTag) result.Append(c);
        }
        return result.ToString();
    }
}
