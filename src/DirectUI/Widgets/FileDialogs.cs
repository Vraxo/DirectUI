using NativeFileDialogs.Net;

namespace DirectUI;

public static class FileDialogs
{
    public static string? OpenFile(IDictionary<string, string>? filters = null, string? defaultPath = null)
    {
        try
        {
            NfdStatus result = Nfd.OpenDialog(out string? outPath, filters, defaultPath);

            switch (result)
            {
                case NfdStatus.Ok:
                    return outPath;
                case NfdStatus.Cancelled:
                    return null;
                default:
                    Console.WriteLine($"[NativeFileDialog] Dialog error.");
                    return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[NativeFileDialog] An exception occurred: {ex.Message}");
            return null;
        }
    }

    public static string? PickFolder(string? defaultPath = null)
    {
        try
        {
            NfdStatus result = Nfd.PickFolder(out string? outPath, defaultPath);

            switch (result)
            {
                case NfdStatus.Ok:
                    return outPath;
                case NfdStatus.Cancelled:
                    return null;
                default:
                    Console.WriteLine($"[NativeFileDialog] Dialog error.");
                    return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[NativeFileDialog] An exception occurred: {ex.Message}");
            return null;
        }
    }
}