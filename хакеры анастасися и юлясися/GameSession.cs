using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace хакеры_анастасися_и_юлясися
{
    public class GameSession
    {
        private GridMap _gridMap;
        private List<Virus> _viruses;
        private DispatcherTimer _gameTimer;
        private DateTime _startTime;
        private TimeSpan _levelTimeLimit;
        private bool _isRunning;
        private Node _sourceNode;
        private Node _targetNode;
        private double _canvasWidth;
        private double _canvasHeight;

        public event EventHandler<VirusMovedEventArgs> VirusMoved;
        public event EventHandler<WireTouchedEventArgs> WireTouched;
        public event EventHandler<LevelCompletedEventArgs> LevelCompleted;
        public event EventHandler<TimerTickEventArgs> TimerTick;
        public event EventHandler<WireConnectedEventArgs> WireConnected;

        public GridMap GridMap => _gridMap;
        public List<Virus> Viruses => _viruses;
        public bool IsRunning => _isRunning;
        public Node SourceNode => _sourceNode;
        public Node TargetNode => _targetNode;

        public GameSession(int gridRows, int gridCols, double cellSize, double canvasWidth, double canvasHeight, double offsetX, double offsetY, int virusCount = 3, int timeLimitSeconds = 60)
        {
            _canvasWidth = canvasWidth;
            _canvasHeight = canvasHeight;


            _gridMap = new GridMap(gridRows, gridCols, cellSize, offsetX, offsetY);
            _viruses = new List<Virus>();
            _levelTimeLimit = TimeSpan.FromSeconds(timeLimitSeconds);

            var (source, target) = _gridMap.SetRandomSourceAndTarget();
            _sourceNode = source;
            _targetNode = target;

            int blockedCount = new Random().Next(5, 11);
            _gridMap.SetRandomBlockedNodes(blockedCount);


            InitializeViruses(virusCount);

            _gameTimer = new DispatcherTimer();
            _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            _gameTimer.Tick += GameTimer_Tick;
        }

        private void InitializeViruses(int count)
        {
            Random rand = new Random();
            for (int i = 0; i < count; i++)
            {
                double x = rand.Next(100, (int)_canvasWidth - 100);
                double y = rand.Next(100, (int)_canvasHeight - 100);
                double speedX = (rand.NextDouble() - 0.5) * 100;
                double speedY = (rand.NextDouble() - 0.5) * 100;

                Virus virus = new Virus(x, y, speedX, speedY, 15, _canvasWidth, _canvasHeight);
                _viruses.Add(virus);
            }
        }

        public void Start()
        {
            _isRunning = true;
            _startTime = DateTime.Now;
            _gameTimer.Start();
        }

        public void Pause()
        {
            _isRunning = false;
            _gameTimer.Stop();
        }

        public void Resume()
        {
            _isRunning = true;
            _gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            double deltaTime = 0.016;

            foreach (var virus in _viruses)
            {
                virus.Update(deltaTime);

                VirusMoved?.Invoke(this, new VirusMovedEventArgs(virus));

                CheckVirusWireCollisions(virus);
            }

            TimeSpan elapsed = DateTime.Now - _startTime;
            TimeSpan remaining = _levelTimeLimit - elapsed;

            TimerTick?.Invoke(this, new TimerTickEventArgs(remaining));

            if (remaining.TotalSeconds <= 0)
            {
                EndGame(false);
            }

            if (CheckVictoryCondition())
            {
                EndGame(true);
            }
        }

        private void CheckVirusWireCollisions(Virus virus)
        {
            foreach (var wire in _gridMap.Wires)
            {
                if (wire.IsBroken) continue;

                double detectionRadius = virus.Radius + 10;

                if (wire.IntersectsWithPoint(virus.X, virus.Y, detectionRadius))
                {
                    wire.IsBroken = true;
                    System.Diagnostics.Debug.WriteLine($"WIRE BROKEN! Virus at ({virus.X:F1}, {virus.Y:F1}), Radius: {detectionRadius}, Wire: ({wire.StartNode?.X}, {wire.StartNode?.Y}) -> ({wire.EndNode?.X}, {wire.EndNode?.Y})");
                    WireTouched?.Invoke(this, new WireTouchedEventArgs(wire, virus));
                }
            }
        }

        public bool TryConnectNodes(Node nodeA, Node nodeB)
        {
            bool success = _gridMap.TryConnect(nodeA, nodeB);

            if (success)
            {
                var wire = _gridMap.Wires[_gridMap.Wires.Count - 1];
                WireConnected?.Invoke(this, new WireConnectedEventArgs(wire, true));
            }
            else
            {
                WireConnected?.Invoke(this, new WireConnectedEventArgs(null, false));
            }

            return success;
        }

        private bool CheckVictoryCondition()
        {
            if (_sourceNode == null || _targetNode == null) return false;

            return IsPathExists(_sourceNode, _targetNode);
        }

        private bool IsPathExists(Node start, Node end)
        {
            HashSet<Node> visited = new HashSet<Node>();
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                Node current = queue.Dequeue();
                if (current == end) return true;

                foreach (var wire in _gridMap.Wires)
                {
                    if (wire.IsBroken) continue;

                    Node next = null;
                    if (wire.StartNode == current)
                        next = wire.EndNode;
                    else if (wire.EndNode == current)
                        next = wire.StartNode;

                    if (next != null && !visited.Contains(next))
                    {
                        visited.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            return false;
        }

        private void EndGame(bool success)
        {
            _isRunning = false;
            _gameTimer.Stop();

            TimeSpan elapsed = DateTime.Now - _startTime;
            LevelCompleted?.Invoke(this, new LevelCompletedEventArgs(success, elapsed));
        }
    }
}
