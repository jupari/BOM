using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Common;

public static class AppModuleConverter
{
    public static List<string> ToList(AppModule modules)
    {
        return Enum.GetValues<AppModule>()
            .Where(m => m != AppModule.None && m != AppModule.All && modules.HasFlag(m))
            .Select(m => m.ToString())
            .ToList();
    }

    public static AppModule FromList(List<string> names)
    {
        var result = AppModule.None;
        foreach (var name in names)
        {
            if (Enum.TryParse<AppModule>(name, out var module) && module != AppModule.None && module != AppModule.All)
            {
                result |= module;
            }
        }
        return result;
    }
}
