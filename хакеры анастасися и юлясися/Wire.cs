using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
{
    namespace NetworkHackGame.Core
    {
        public class Wire : GameObject
        {
            private Node _startNode;
            private Node _endNode;
            private bool _isActive;
            private bool _isBroken;

            public Node StartNode
            {
                get => _startNode;
                set => _startNode = value;
            }
            public Node EndNode
            {
                get => _endNode;
                set => _endNode = value;
            }
            public bool IsActive
            {
                get => _isActive;
                set => _isActive = value;
            }
            public bool IsBroken
            {
                get => _isBroken;
                set => _isBroken = value;
            }

            public Wire(Node start, Node end) : base(start.X, start.Y)
            {
                _startNode = start;
                _endNode = end;
                _isActive = true;
                _isBroken = false;
            }
            public override void Update(double deltaTime)
            {
            }
            public bool IntersectsWithPoint(double px, double py, double threshold = 10.0)
            {
                if (_startNode == null || _endNode == null) return false;

                double x1 = _startNode.X;
                double y1 = _startNode.Y;
                double x2 = _endNode.X;
                double y2 = _endNode.Y;

                double lineLength = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
                if (lineLength == 0) return false;

                double distance = Math.Abs((y2 - y1) * px - (x2 - x1) * py + x2 * y1 - y2 * x1) / lineLength;

                double dotProduct = ((px - x1) * (x2 - x1) + (py - y1) * (y2 - y1)) / (lineLength * lineLength);

                return distance < threshold && dotProduct >= 0 && dotProduct <= 1;
            }
        }
    }
}
