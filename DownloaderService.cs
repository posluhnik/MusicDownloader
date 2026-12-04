using System.Diagnostics;

public class DownloadService
{
    public async Task<bool> DownloadAsync(string url, string folder)
    {
        Directory.CreateDirectory(folder);

        var startInfo = new ProcessStartInfo
        {
            FileName = "yt-dlp",
            UseShellExecute = false,

            ArgumentList =
            {
                "--extract-audio",
                "--audio-format", "mp3",
                "--embed-metadata",
                "--no-playlist",
                "--no-overwrites",
                "-o", Path.Combine(folder, "%(title)s.%(ext)s"),
                "--",
                url
            }
        };

        using var process = Process.Start(startInfo);

        if (process == null)
            return false;

        await process.WaitForExitAsync();

        return process.ExitCode == 0;
    }
}