var downloader = new DownloadService();

List<string> urls = new List<string>();

Console.WriteLine("Insert your url and click enter to insert the next one (and so on) (type 'exit' to end input)");

bool endInput = false;

while (!endInput)
{
    string? input = Console.ReadLine();
    
    if (!string.IsNullOrEmpty(input))
    {
        if (input.ToLower() == "exit")
        {
            endInput = true;
        }
        else
        {
            urls.Add(input);
        }
    }
}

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
        
    else 
    {
        Console.WriteLine("Download failed");
    }
    
    Console.WriteLine("-------------------------");
}