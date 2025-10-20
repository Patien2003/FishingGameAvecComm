using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame
{
    public class GameEventArgs : EventArgs
    {
        public string Message { get; }

        public GameEventArgs(string message)
        {
            Message = message;
        }
    }
}
