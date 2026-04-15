using System;
using System.IO;
using System.Text.Json;

namespace AvaloniaApp.Services;

public class SessionData
{
    public string Email { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
}

public static class SessionService
{
    private static string SessionFile => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "session.json");

    public static void SaveSession(string email)
    {
        var data = new SessionData
        {
            Email = email,
            Expiration = DateTime.UtcNow.AddDays(7) // Valid for 7 days
        };

        var json = JsonSerializer.Serialize(data);
        File.WriteAllText(SessionFile, json);
    }

    public static SessionData? LoadSession()
    {
        if (!File.Exists(SessionFile)) return null;

        try
        {
            var json = File.ReadAllText(SessionFile);
            var data = JsonSerializer.Deserialize<SessionData>(json);

            if (data != null && data.Expiration > DateTime.UtcNow)
            {
                return data;
            }
        }
        catch
        {
            // Ignore errors, just return null
        }

        return null;
    }

    public static void ClearSession()
    {
        if (File.Exists(SessionFile))
        {
            File.Delete(SessionFile);
        }
    }
}
