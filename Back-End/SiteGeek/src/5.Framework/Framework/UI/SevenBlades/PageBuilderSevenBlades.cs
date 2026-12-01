using Framework.UI.SevenBlades.Interfaces;
using System.Text;

namespace Framework.UI.SevenBlades;

public class PageBuilderSevenBlades : IPageBuilderSevenBlades
{
    private readonly List<string> _cssParts;
    private readonly List<string> _scriptParts;

    public PageBuilderSevenBlades()
    {
        _scriptParts = new List<string>();
        _cssParts = new List<string>();
    }

    public void AddScriptParts(params string[] parts)
    {
        if (parts == null) return;
        foreach (var text in parts)
            if (!string.IsNullOrEmpty(text))
                _scriptParts.Add(text);
    }

    public void AppendScriptParts(params string[] parts)
    {
        if (parts == null) return;
        foreach (var text in parts)
            if (!string.IsNullOrEmpty(text))
                _scriptParts.Insert(0, text);
    }

    public string GenerateScripts()
    {
        var stringBuilder = new StringBuilder();
        foreach (var item in _scriptParts.Distinct())
        {
            stringBuilder.AppendFormat("<script src=\"{0}\" type=\"text/javascript\"></script>", item);
            stringBuilder.Append(Environment.NewLine);
        }

        return stringBuilder.ToString();
    }

    public void AddCssFileParts(params string[] parts)
    {
        if (parts == null) return;
        foreach (var text in parts)
            if (!string.IsNullOrEmpty(text))
                _cssParts.Add(text);
    }

    public void AppendCssFileParts(params string[] parts)
    {
        if (parts == null) return;
        foreach (var text in parts)
            if (!string.IsNullOrEmpty(text))
                _cssParts.Insert(0, text);
    }

    public string GenerateCssFiles()
    {
        var stringBuilder = new StringBuilder();
        foreach (var item in _cssParts.Distinct())
        {
            stringBuilder.AppendFormat("<link href=\"{0}\" rel=\"stylesheet\" type=\"text/css\" />", item);
            stringBuilder.Append(Environment.NewLine);
        }

        return stringBuilder.ToString();
    }
}
