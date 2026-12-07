using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using хакеры_анастасися_и_юлясися;

namespace хакеры_анастасися_и_юлясися
{
    public class GridMap
    {
        private Node[,] _nodes;
        private List<Wire> _wires;
        private int _rows;
        private int _cols;
        private double _cellSize;
        private double _offsetX;
        private double _offsetY;

        public int Rows => _rows;
        public int Cols => _cols;
        public double CellSize => _cellSize;
        public List<Wire> Wires => _wires;

        public GridMap(int rows, int cols, double cellSize, double offsetX, double offsetY)
        {
            _rows = rows;
            _cols = cols;
            _cellSize = cellSize;
            _offsetX = offsetX;
            _offsetY = offsetY;
            _nodes = new Node[rows, cols];
            _wires = new List<Wire>();

            InitializeNodes();
        }

        private void InitializeNodes()
        {
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    double x = _offsetX + col * _cellSize;
                    double y = _offsetY + row * _cellSize;
                    _nodes[row, col] = new Node(x, y, row, col);
                }
            }
        }

        public Node GetNode(int row, int col)
        {
            if (row < 0 || row >= _rows || col < 0 || col >= _cols)
                return null;
            return _nodes[row, col];
        }

        public IEnumerable<Node> GetAllNodes()
        {
            for (int row = 0; row < _rows; row++)
            {
                for (int col = 0; col < _cols; col++)
                {
                    yield return _nodes[row, col];
                }
            }
        }

        public bool TryConnect(Node nodeA, Node nodeB)
        {
            if (nodeA.Row != nodeB.Row && nodeA.Col != nodeB.Col)
                return false;

            if (nodeA == nodeB)
                return false;

            if (WouldIntersectExistingWires(nodeA, nodeB))
                return false;
            
            if (nodeA.IsBlocked || nodeB.IsBlocked)
                return false;

            if (PassesThroughBlockedNode(nodeA, nodeB))
                return false;

            Wire wire = new Wire(nodeA, nodeB);
            _wires.Add(wire);
            nodeA.IsConnected = true;
            nodeB.IsConnected = true;

            return true;
        }
        private bool PassesThroughBlockedNode(Node nodeA, Node nodeB)
        {
            if (nodeA.Row == nodeB.Row)
            {
                int row = nodeA.Row;
                int colStart = Math.Min(nodeA.Col, nodeB.Col);
                int colEnd = Math.Max(nodeA.Col, nodeB.Col);

                for (int col = colStart + 1; col < colEnd; col++)
                {
                    if (_nodes[row, col].IsBlocked)
                        return true;
                }
            }
            else if (nodeA.Col == nodeB.Col)
            {
                int col = nodeA.Col;
                int rowStart = Math.Min(nodeA.Row, nodeB.Row);
                int rowEnd = Math.Max(nodeA.Row, nodeB.Row);

                for (int row = rowStart + 1; row < rowEnd; row++)
                {
                    if (_nodes[row, col].IsBlocked)
                        return true;
                }
            }

            return false;
        }

        private bool WouldIntersectExistingWires(Node nodeA, Node nodeB)
        {
            foreach (var wire in _wires)
            {
                if (wire.StartNode == null || wire.EndNode == null) continue;
                if (wire.IsBroken) continue;

                if (DoLinesIntersect(nodeA.X, nodeA.Y, nodeB.X, nodeB.Y,
                    wire.StartNode.X, wire.StartNode.Y, wire.EndNode.X, wire.EndNode.Y))
                {
                    return true;
                }
            }
            return false;
        }

        private bool DoLinesIntersect(double x1, double y1, double x2, double y2,
            double x3, double y3, double x4, double y4)
        {
            double denom = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
            if (Math.Abs(denom) < 0.001) return false; 

            double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / denom;
            double u = -((x1 - x2) * (y1 - y3) - (y1 - y2) * (x1 - x3)) / denom;

            return t > 0.01 && t < 0.99 && u > 0.01 && u < 0.99;
        }

        public void RemoveWire(Wire wire)
        {
            _wires.Remove(wire);
        }

        public Node FindNodeByCoordinates(double x, double y, double tolerance = 20)
        {
            foreach (var node in GetAllNodes())
            {
                double dx = node.X - x;
                double dy = node.Y - y;
                if (Math.Sqrt(dx * dx + dy * dy) < tolerance)
                    return node;
            }
            return null;
        }

        public (Node source, Node target) SetRandomSourceAndTarget()
        {
            Random rand = new Random();

            int sourceRow = rand.Next(_rows);
            Node source = _nodes[sourceRow, 0];
            source.IsSource = true;

            int targetRow = rand.Next(_rows);
            Node target = _nodes[targetRow, _cols - 1];
            target.IsTarget = true;

            return (source, target);
        }
        public void SetRandomBlockedNodes(int count)
        {
            Random rand = new Random();
            int placed = 0;

            while (placed < count)
            {
                int row = rand.Next(_rows);
                int col = rand.Next(_cols);
                Node node = _nodes[row, col];

                if (!node.IsSource && !node.IsTarget && !node.IsBlocked)
                {
                    node.IsBlocked = true;
                    placed++;
                }
            }
        }

    }

}
