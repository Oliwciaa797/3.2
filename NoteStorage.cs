using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace notatnik;

public static class NoteStorage
{
    private static string? _resolvedPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static string FilePath
    {
        get
        {
            if (_resolvedPath != null)
            {
                return _resolvedPath;
            }

            try
            {
                string currentDirFile = Path.Combine(Directory.GetCurrentDirectory(), "notatki.json");
                if (File.Exists(currentDirFile) || Directory.GetFiles(Directory.GetCurrentDirectory(), "*.csproj").Length > 0)
                {
                    _resolvedPath = currentDirFile;
                    return _resolvedPath;
                }

                string baseDirFile = Path.Combine(AppContext.BaseDirectory, "notatki.json");
                if (File.Exists(baseDirFile))
                {
                    _resolvedPath = baseDirFile;
                    return _resolvedPath;
                }

                _resolvedPath = baseDirFile;
            }
            catch
            {
                _resolvedPath = Path.Combine(AppContext.BaseDirectory, "notatki.json");
            }

            return _resolvedPath;
        }
    }

    public static List<Note> LoadNotes()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var notes = JsonSerializer.Deserialize<List<Note>>(json, JsonOptions);
                return notes ?? new List<Note>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd podczas odczytu pliku: {ex.Message}");
        }

        return new List<Note>();
    }

    public static void SaveNotes(IEnumerable<Note> notes)
    {
        string json = JsonSerializer.Serialize(notes, JsonOptions);
        File.WriteAllText(FilePath, json);
    }
}
