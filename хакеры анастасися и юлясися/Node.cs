using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace хакеры_анастасися_и_юлясися
{
    public class Node : GameObject
    {
        private bool _isSource;
        private bool _isTarget;
        private bool _isConnected;
        public bool IsBlocked { get; set; }

        public bool IsSource
        {
            get => _isSource;
            set => _isSource = value;
        }

        public bool IsTarget
        {
            get => _isTarget;
            set => _isTarget = value;
        }

        public bool IsConnected
        {
            get => _isConnected;
            set => _isConnected = value;
        }

        public int Row { get; set; }

        public int Col { get; set; }

        public Node(double x, double y, int row, int col) : base(x, y)
        {
            Row = row;
            Col = col;
            _isConnected = false;
        }

        public override void Update(double deltaTime)
        {
        }
    }
}


