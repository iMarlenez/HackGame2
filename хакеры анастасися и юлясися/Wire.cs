using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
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
            public bool IntersectsWithPoint(double px, double py, double threshold = 20.0)
            {
                if (_startNode == null || _endNode == null) return false;

                double x1 = _startNode.X;
                double y1 = _startNode.Y;
                double x2 = _endNode.X;
                double y2 = _endNode.Y;

            double dx = x2 - x1;
            double dy = y2 - y1;

            
            if (dx == 0 && dy == 0)
            {
                double dist = Math.Sqrt((px - x1) * (px - x1) + (py - y1) * (py - y1));
                return dist <= threshold;
            }

            
            double t = ((px - x1) * dx + (py - y1) * dy) / (dx * dx + dy * dy);

            
            t = Math.Max(0, Math.Min(1, t));

           
            double closestX = x1 + t * dx;
            double closestY = y1 + t * dy;

            
            double distance = Math.Sqrt((px - closestX) * (px - closestX) + (py - closestY) * (py - closestY));

            return distance <= threshold;
        }
    }
}

