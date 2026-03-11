using System;
using System.Net;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Starting web data collection...\n");

        // Try real web first; if the sandbox blocks internet/DNS, we fall back to sample data.
        string jsonApiUrl = "https://jsonplaceholder.typicode.com/posts/1";
        string htmlPageUrl = "https://example.org";

        string jsonText = TryDownload(jsonApiUrl);
        if (jsonText == null)
        {
            Console.WriteLine("Network blocked (NameResolutionFailure). Using offline sample JSON.\n");
            jsonText = "{ \"userId\": 1, \"id\": 1, \"title\": \"Sample title\", \"body\": \"Sample body\" }";
        }

        Console.WriteLine("JSON text:");
        Console.WriteLine(jsonText);
        Console.WriteLine();

        Console.WriteLine("Extracted from JSON (simple regex):");
        Console.WriteLine("  userId: " + ExtractJsonValue(jsonText, "userId"));
        Console.WriteLine("  id    : " + ExtractJsonValue(jsonText, "id"));
        Console.WriteLine("  title : " + ExtractJsonValue(jsonText, "title"));
        Console.WriteLine("  body  : " + ExtractJsonValue(jsonText, "body"));
        Console.WriteLine();

        string htmlText = TryDownload(htmlPageUrl);
        if (htmlText == null)
        {
            Console.WriteLine("Network blocked (NameResolutionFailure). Using offline sample HTML.\n");
            htmlText = "<html><head><title>Sample Page</title></head><body>Hello</body></html>";
        }

        Console.WriteLine("HTML title:");
        Console.WriteLine("  " + ExtractTitle(htmlText));

        Console.WriteLine("\nDone. Press Enter to exit.");
        Console.ReadLine();
    }

    static string TryDownload(string url)
    {
        try
        {
            using (var client = new WebClient())
            {
                // Some sites require a User-Agent; harmless for others.
                client.Headers["User-Agent"] = "Mozilla/5.0 (C# WebDataCollector)";
                return client.DownloadString(url);
            }
        }
        catch (Exception)
        {
            return null; // fallback to offline data
        }
    }

    static string ExtractTitle(string html)
    {
        if (string.IsNullOrEmpty(html))
            return "(empty HTML)";

        Match m = Regex.Match(
            html,
            "<title>\\s*(.+?)\\s*</title>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline
        );

        return m.Success ? m.Groups[1].Value : "(no <title> found)";
    }

    // Very simple JSON value extractor for demo purposes (handles "key": "string" or "key": number)
    static string ExtractJsonValue(string json, string key)
    {
        if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            return "(missing)";

        // matches: "key" : "value"  OR  "key" : 123
        string pattern = "\""+ Regex.Escape(key) + "\"\\s*:\\s*(\"(?<s>.*?)\"|(?<n>-?\\d+(\\.\\d+)?))";
        Match m = Regex.Match(json, pattern, RegexOptions.Singleline);

        if (!m.Success) return "(not found)";
        if (m.Groups["s"].Success) return m.Groups["s"].Value;
        if (m.Groups["n"].Success) return m.Groups["n"].Value;
        return "(not found)";
    }
}
