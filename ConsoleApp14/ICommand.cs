using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YouTubeCommandApp
{
    /// <summary>
    /// интерфейс команды
    /// </summary>
    public interface ICommand
    {
        Task ExecuteAsync();
    }
}
