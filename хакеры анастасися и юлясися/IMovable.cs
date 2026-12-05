using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
{
    public interface IMovable
    {
        double SpeedX { get; set; }
        double SpeedY { get; set; }
        void Move(double deltaTime);
    }
}
