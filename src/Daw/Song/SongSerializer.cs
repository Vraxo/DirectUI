using System;
using System.IO;
using System.Text.Json;

namespace Daw.Song;

public static class SongSerializer
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void Save(Song song, string filePath)
    {
        try
        {
            string jsonString = JsonSerializer.Serialize(song, _options);
            File.WriteAllText(filePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving song to '{filePath}': {ex.Message}");
        }
    }

    public static Song? Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File not found at '{filePath}'.");
            return null;
        }

        try
        {
            string jsonString = File.ReadAllText(filePath);
            var song = JsonSerializer.Deserialize<Song>(jsonString, _options);
            return song;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading song from '{filePath}': {ex.Message}");
            return null;
        }
    }
}