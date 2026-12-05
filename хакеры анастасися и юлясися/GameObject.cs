using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
{
    public abstract class GameObject
    {
        private double _x;
        private double _y;

        public double X
        {
            get => _x;
            set => _x = value;
        }

        public double Y
        {
            get => _y;
            set => _y = value;
        }

        public Guid Id { get; private set; }

        protected GameObject(double x, double y)
        {
            _x = x;
            _y = y;
            Id = Guid.NewGuid();
        }

        public abstract void Update(double deltaTime);
    }
}


