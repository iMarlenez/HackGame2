using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using хакеры_анастасися_и_юлясися.NetworkHackGame.Core;

namespace хакеры_анастасися_и_юлясися
{
    public class VirusMovedEventArgs : EventArgs
    {
        public Virus Virus { get; set; }

        public VirusMovedEventArgs(Virus virus)
        {
            Virus = virus;
        }
    }

    public class WireTouchedEventArgs : EventArgs
    {
        public Wire Wire { get; set; }
        public Virus Virus { get; set; }

        public WireTouchedEventArgs(Wire wire, Virus virus)
        {
            Wire = wire;
            Virus = virus;
        }
    }

    public class LevelCompletedEventArgs : EventArgs
    {
        public bool Success { get; set; }
        public TimeSpan ElapsedTime { get; set; }

        public LevelCompletedEventArgs(bool success, TimeSpan elapsedTime)
        {
            Success = success;
            ElapsedTime = elapsedTime;
        }
    }

    public class TimerTickEventArgs : EventArgs
    {
        public TimeSpan RemainingTime { get; set; }

        public TimerTickEventArgs(TimeSpan remainingTime)
        {
            RemainingTime = remainingTime;
        }
    }

    public class WireConnectedEventArgs : EventArgs
    {
        public Wire Wire { get; set; }
        public bool Success { get; set; }

        public WireConnectedEventArgs(Wire wire, bool success)
        {
            Wire = wire;
            Success = success;
        }
    }
}
