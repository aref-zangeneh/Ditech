namespace Framework.UI.SevenBlades.Interfaces;

public interface IPageBuilderSevenBlades
{
    void AddCssFileParts(params string[] parts);
    void AddScriptParts(params string[] parts);
    void AppendCssFileParts(params string[] parts);
    void AppendScriptParts(params string[] parts);
    string GenerateCssFiles();
    string GenerateScripts();
}
