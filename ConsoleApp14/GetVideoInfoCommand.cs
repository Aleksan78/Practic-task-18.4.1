using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeExplode;

namespace YouTubeCommandApp
{/// <summary>
/// получение информации о видео
/// </summary>
    class GetVideoInfoCommand : ICommand
    {
        private readonly YoutubeClient _client;
        private readonly string _url;

        public GetVideoInfoCommand(YoutubeClient client, string url)
        {
            _client = client;
            _url = url;
        }

        public async Task ExecuteAsync()
        {
            var video = await _client.Videos.GetAsync(_url);
            Console.WriteLine("\nИнформация о видео:");
            Console.WriteLine($"Название: {video.Title}");
            Console.WriteLine($"Автор: {video.Author}");
            Console.WriteLine($"Описание: {video.Description}");
            Console.WriteLine($"Длительность: {video.Duration}");
        }
    }
}
