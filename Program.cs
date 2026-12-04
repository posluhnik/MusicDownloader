var downloader = new DownloadService();

string[] urls =
[
    "https://soundcloud.com/artist/track1",
    "https://soundcloud.com/artist/track2",
    "https://soundcloud.com/artist/track3"
];

string folder = "./music";

foreach (var url in urls)
{
    var success = await downloader.DownloadAsync(url, folder);

    if (success)
        Console.WriteLine("Downloaded successfully");
    else
        Console.WriteLine("Download failed");
}