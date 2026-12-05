using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
{
    public class Virus : GameObject, IMovable
    {
        private double _speedX;
        private double _speedY;
        private double _radius;

        
        public double SpeedX
        {
            get => _speedX;
            set => _speedX = value;
        }

        
        public double SpeedY
        {
            get => _speedY;
            set => _speedY = value;
        }

        public double Radius
        {
            get => _radius;
            set => _radius = value;
        }

        private double _canvasWidth;
        private double _canvasHeight;

        public Virus(double x, double y, double speedX, double speedY, double radius, double canvasWidth, double canvasHeight)
            : base(x, y)
        {
            _speedX = speedX;
            _speedY = speedY;
            _radius = radius;
            _canvasWidth = canvasWidth;
            _canvasHeight = canvasHeight;
        }

        
        public void Move(double deltaTime)
        {
            X += _speedX * deltaTime;
            Y += _speedY * deltaTime;

            
            if (X - _radius < 0 || X + _radius > _canvasWidth)
            {
                _speedX = -_speedX;
                X = Math.Max(_radius, Math.Min(_canvasWidth - _radius, X));
            }

            if (Y - _radius < 0 || Y + _radius > _canvasHeight)
            {
                _speedY = -_speedY;
                Y = Math.Max(_radius, Math.Min(_canvasHeight - _radius, Y));
            }
        }

        public override void Update(double deltaTime)
        {
            Move(deltaTime);
        }
    }
}
