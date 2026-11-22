namespace ERP.api.Services;

public static class CodeGenerator
{
    public static string Temp() => $"TMP-{Guid.NewGuid():N}"[..20];
    public static string Format(string prefix, int id) => $"{prefix}-{id:D4}";
}