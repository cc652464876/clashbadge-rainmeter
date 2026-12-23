using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

internal static class ClashBadgeControl
{
    private const ushort Shift = 0x10;
    private const ushort Control = 0x11;
    private const ushort Alt = 0x12;
    private const uint InputKeyboard = 1;
    private const uint KeyUp = 2;

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public InputData Data;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputData
    {
        [FieldOffset(0)] public KeyboardInput Keyboard;
        [FieldOffset(0)] public MouseInput Mouse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort VirtualKey;
        public ushort ScanCode;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    // The native INPUT union is sized by its largest member, even for keyboard events.
    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint Data;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint count, Input[] inputs, int inputSize);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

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

    private static Input KeyEvent(ushort key, bool release)
    {
        return new Input
        {
            Type = InputKeyboard,
            Data = new InputData { Keyboard = new KeyboardInput { VirtualKey = key, Flags = release ? KeyUp : 0 } }
        };
    }

    private static void SendModeHotkey(ushort key)
    {
        ushort[] chord = { Alt, Control, Shift, key };
        int[] occupiedKeys = { Alt, Control, Shift, key, 0x5B, 0x5C };
        foreach (int occupiedKey in occupiedKeys)
            if (GetAsyncKeyState(occupiedKey) < 0)
                throw new InvalidOperationException("Release the shortcut keys and click again.");

        var inputs = new Input[chord.Length * 2];
        for (int index = 0; index < chord.Length; index++)
        {
            inputs[index] = KeyEvent(chord[index], false);
            inputs[inputs.Length - 1 - index] = KeyEvent(chord[index], true);
        }

        int size = Marshal.SizeOf(typeof(Input));
        int sent = (int)SendInput((uint)inputs.Length, inputs, size);
        if (sent == inputs.Length) return;

        int error = Marshal.GetLastWin32Error();
        int pressed = Math.Min(sent, chord.Length);
        int released = Math.Max(0, sent - chord.Length);
        for (int index = pressed - released - 1; index >= 0; index--)
            SendInput(1, new[] { KeyEvent(chord[index], true) }, size);
        throw new InvalidOperationException("Windows could not send the Clash shortcut (error " + error + ").");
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
            if (args.Length != 1 || (args[0] != "two" && args[0] != "three"))
                throw new InvalidOperationException("Invalid mode cycle.");
            bool threeModes = args[0] == "three";
            Uri endpoint;
            string secret;
            ReadControllerSettings(out endpoint, out secret);

            string current = ReadMode(endpoint, secret);
            string mode;
            ushort key;
            switch (current)
            {
                case "global":
                    mode = "direct";
                    key = '3';
                    break;
                case "direct":
                case "rule":
                    if (threeModes && current == "direct")
                    {
                        mode = "rule";
                        key = '1';
                    }
                    else
                    {
                        mode = "global";
                        key = '2';
                    }
                    break;
                default:
                    throw new InvalidOperationException("Clash did not report a recognized mode.");
            }
            SendModeHotkey(key);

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
                Thread.Sleep(75);
            } while (timer.ElapsedMilliseconds < 2200);

            throw new InvalidOperationException("Clash did not confirm the hotkey for " + mode + " mode.");
        }
        catch (Exception error)
        {
            Console.WriteLine("ERROR|" + error.Message);
            return 1;
        }
    }
}
