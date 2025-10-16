

using YoutubeExplode;

namespace YouTubeCommandApp
{

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Введите ссылку на YouTube-видео:");
            string url = Console.ReadLine();

            var client = new YoutubeClient();
            var invoker = new Invoker();

            // 1. Получаем информацию
            var infoCommand = new GetVideoInfoCommand(client, url);
            invoker.SetCommand(infoCommand);
            await invoker.RunAsync();

            // 2. Предлагаем скачать
            Console.WriteLine("\nСкачать это видео? (y/n):");
            string choice = Console.ReadLine()?.ToLower();

            if (choice == "y")
            {
                var downloadCommand = new DownloadVideoCommand(client, url, "video.mp4");
                invoker.SetCommand(downloadCommand);
                await invoker.RunAsync();
            }

            Console.WriteLine("\nГотово!");
            Console.ReadKey();
        }
    }
}
