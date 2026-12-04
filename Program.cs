var downloader = new DownloadService();

string[] urls =
[
    "https://soundcloud.com/paczany-paczany/ajletov-poslednyaya-poema",
    "https://soundcloud.com/neobots/electric-wizard-dopethrone",
    "https://soundcloud.com/natasolheim/ive-wasted-so-much-time"
];

string folder = "./music";

foreach (var url in urls)
{
    var success = await downloader.DownloadAsync(url, folder);
    
    Console.WriteLine("-------------------------");
    Console.WriteLine(url);

    if (success)
    {
        Console.WriteLine("Downloaded successfully");
    }
        
    else {
        Console.WriteLine("Download failed");
    }
    
    Console.WriteLine("-------------------------");
}