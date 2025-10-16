using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Converter;

namespace YouTubeCommandApp
{/// <summary>
/// скачивание видео
/// </summary>
    class DownloadVideoCommand : ICommand
    {
        private readonly YoutubeClient _client;
        private readonly string _url;
        private readonly string _filePath;

        public DownloadVideoCommand(YoutubeClient client, string url, string filePath)
        {
            _client = client;
            _url = url;
            _filePath = filePath;
        }

        public async Task ExecuteAsync()
        {
            Console.WriteLine("\n⬇️ Скачивание видео началось...");
            await _client.Videos.DownloadAsync(_url, _filePath, builder => builder.SetPreset(ConversionPreset.UltraFast));
            Console.WriteLine($"Видео сохранено: {_filePath}");
        }
    }
}
