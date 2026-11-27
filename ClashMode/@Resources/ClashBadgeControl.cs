using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

internal static class ClashBadgeControl
{
    private static void ReadControllerSettings(out Uri endpoint, out string secret)
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\ClashBadge.ini");
        if (!File.Exists(path))
            throw new InvalidOperationException("Create ClashBadge.ini from ClashBadge.example.ini first.");

        string address = "";
        secret = null;
        bool inVariables = false;
        foreach (var line in File.ReadLines(path))
        {
            string entry = line.Trim();
            if (entry.StartsWith("[") && entry.EndsWith("]"))
            {
                inVariables = entry.Equals("[Variables]", StringComparison.OrdinalIgnoreCase);
                continue;
            }

            int separator = entry.IndexOf('=');
            if (!inVariables || separator < 0) continue;

            string key = entry.Substring(0, separator).Trim();
            string value = entry.Substring(separator + 1).Trim();
            if (key.Equals("ControllerAddress", StringComparison.OrdinalIgnoreCase)) address = value;
            if (key.Equals("ControllerSecret", StringComparison.OrdinalIgnoreCase)) secret = value;
        }

        if (address.Length == 0 || !Uri.TryCreate("http://" + address + "/configs", UriKind.Absolute, out endpoint) ||
            endpoint.AbsolutePath != "/configs" || endpoint.UserInfo.Length != 0 ||
            endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0)
            throw new InvalidOperationException("Set ControllerAddress to the Clash controller host and port in ClashBadge.ini.");
        if (secret == null)
            throw new InvalidOperationException("Set ControllerSecret in ClashBadge.ini.");
    }

    private static HttpWebRequest CreateRequest(Uri endpoint, string secret)
    {
        var request = (HttpWebRequest)WebRequest.Create(endpoint);
        request.Proxy = null;
        request.AllowAutoRedirect = false;
        request.Timeout = 800;
        request.ReadWriteTimeout = 800;
        if (secret.Length != 0) request.Headers["Authorization"] = "Bearer " + secret;
        return request;
    }

    private static void WriteMode(Uri endpoint, string secret, string mode)
    {
        var request = CreateRequest(endpoint, secret);
        request.Method = "PATCH";
        request.ContentType = "application/json";
        byte[] payload = Encoding.UTF8.GetBytes("{\"mode\":\"" + mode + "\"}");
        request.ContentLength = payload.Length;
        using (var stream = request.GetRequestStream())
        {
            stream.Write(payload, 0, payload.Length);
        }
        using (var response = (HttpWebResponse)request.GetResponse())
        {
            int status = (int)response.StatusCode;
            if (status < 200 || status >= 300)
                throw new InvalidOperationException("Mihomo rejected the mode change (HTTP " + status + ").");
        }
    }

    private static string ReadMode(Uri endpoint, string secret)
    {
        var request = CreateRequest(endpoint, secret);
        using (var response = request.GetResponse())
        using (var reader = new StreamReader(response.GetResponseStream()))
        {
            var match = Regex.Match(reader.ReadToEnd(), "\"mode\"\\s*:\\s*\"(global|direct|rule)\"", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value.ToLowerInvariant() : "unknown";
        }
    }

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1 || (args[0] != "global" && args[0] != "direct" && args[0] != "rule"))
                throw new InvalidOperationException("Invalid mode.");
            string mode = args[0];
            Uri endpoint;
            string secret;
            ReadControllerSettings(out endpoint, out secret);
            WriteMode(endpoint, secret, mode);

            var timer = Stopwatch.StartNew();
            do
            {
                try
                {
                    if (ReadMode(endpoint, secret) == mode)
                    {
                        Console.WriteLine("OK|" + mode);
                        return 0;
                    }
                }
                catch (IOException) { }
                catch (WebException) { }
                Thread.Sleep(100);
            } while (timer.ElapsedMilliseconds < 2000);

            throw new InvalidOperationException("Mihomo did not report the requested mode.");
        }
        catch (Exception error)
        {
            Console.WriteLine("ERROR|" + error.Message);
            return 1;
        }
    }
}
