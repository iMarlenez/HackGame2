using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using хакеры_анастасися_и_юлясися;

namespace NetworkHackGame
{
    
    public partial class GameWindow : Window
    {
        private GameSession _gameSession;
        private Dictionary<Guid, Ellipse> _virusVisuals;
        private Dictionary<Guid, Ellipse> _nodeVisuals;
        private Dictionary<Guid, Line> _wireVisuals;
        private Node _selectedNode;
        private Line _temporaryLine;
        private bool _isDragging;

        private int _virusCount;
        private int _timeLimit;

       
        private double _offsetX;
        private double _offsetY;

        public GameWindow(int virusCount, int timeLimit)
        {
            InitializeComponent();

            _virusCount = virusCount;
            _timeLimit = timeLimit;
            _virusVisuals = new Dictionary<Guid, Ellipse>();
            _nodeVisuals = new Dictionary<Guid, Ellipse>();
            _wireVisuals = new Dictionary<Guid, Line>();

            Loaded += GameWindow_Loaded;
        }

        private void GameWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            
            double availableWidth = GameCanvas.ActualWidth - 100; 
            double availableHeight = GameCanvas.ActualHeight - 100;

            int gridRows = 8;
            int gridCols = 10;

            double cellSizeByWidth = availableWidth / gridCols;
            double cellSizeByHeight = availableHeight / gridRows;
            int cellSize = (int)Math.Min(cellSizeByWidth, cellSizeByHeight);

            double gridWidth = gridCols * cellSize;
            double gridHeight = gridRows * cellSize;
            _offsetX = (GameCanvas.ActualWidth - gridWidth) / 2;
            _offsetY = (GameCanvas.ActualHeight - gridHeight) / 2;

            _gameSession = new GameSession(
                gridRows: gridRows,
                gridCols: gridCols,
                cellSize: cellSize,
                canvasWidth: GameCanvas.ActualWidth,
                canvasHeight: GameCanvas.ActualHeight,
                virusCount: _virusCount,
                timeLimitSeconds: _timeLimit,
                offsetX: _offsetX,
                offsetY: _offsetY
            );

            
            _gameSession.VirusMoved += OnVirusMoved;
            _gameSession.WireTouched += OnWireTouched;
            _gameSession.LevelCompleted += OnLevelCompleted;
            _gameSession.TimerTick += OnTimerTick;
            _gameSession.WireConnected += OnWireConnected;

            
            DrawGrid();

            
            DrawNodes();

           
            DrawViruses();

            
            _gameSession.Start();
        }

        
        private void DrawGrid()
        {
            if (_gameSession == null) return;

            var gridMap = _gameSession.GridMap;
            SolidColorBrush gridBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));

            for (int col = 0; col <= gridMap.Cols; col++)
            {
                Line line = new Line
                {
                    X1 = _offsetX + col * gridMap.CellSize,
                    Y1 = _offsetY,
                    X2 = _offsetX + col * gridMap.CellSize,
                    Y2 = _offsetY + gridMap.Rows * gridMap.CellSize,
                    Stroke = gridBrush,
                    StrokeThickness = 1,
                    Opacity = 0.3
                };
                GameCanvas.Children.Add(line);
            }

            
            for (int row = 0; row <= gridMap.Rows; row++)
            {
                Line line = new Line
                {
                    X1 = _offsetX,
                    Y1 = _offsetY + row * gridMap.CellSize,
                    X2 = _offsetX + gridMap.Cols * gridMap.CellSize,
                    Y2 = _offsetY + row * gridMap.CellSize,
                    Stroke = gridBrush,
                    StrokeThickness = 1,
                    Opacity = 0.3
                };
                GameCanvas.Children.Add(line);
            }
        }

        
        private void DrawNodes()
        {
            if (_gameSession == null) return;

            foreach (var node in _gameSession.GridMap.GetAllNodes())
            {
                Ellipse ellipse = new Ellipse
                {
                    Width = 20,
                    Height = 20,
                    Fill = Brushes.Transparent,
                    Stroke = new SolidColorBrush(Color.FromRgb(0x00, 0xAA, 0xAA)),
                    StrokeThickness = 2
                };

                
                if (node.IsSource)
                {
                    ellipse.Fill = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x00));
                    ellipse.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Color.FromRgb(0x00, 0xFF, 0x00),
                        BlurRadius = 15,
                        ShadowDepth = 0,
                        Opacity = 0.8
                    };
                }
                if (node.IsBlocked)
                {
                    ellipse.Fill = new SolidColorBrush(Color.FromRgb(0x40, 0x40, 0x40));
                    ellipse.Stroke = new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80));
                    ellipse.StrokeThickness = 2;
                    ellipse.Width = 24;
                    ellipse.Height = 24;
                }
                else if (node.IsBlocked)
                {
                    
                    ellipse.Fill = Brushes.Gray;
                    ellipse.Stroke = Brushes.DarkGray;
                }
                else if (node.IsSource)
                {
                    ellipse.Fill = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x00));
                    ellipse.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Color.FromRgb(0x00, 0xFF, 0x00),
                        BlurRadius = 15,
                        ShadowDepth = 0,
                        Opacity = 0.8
                    };
                }

                else if (node.IsTarget)
                {
                    ellipse.Fill = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
                    ellipse.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Color.FromRgb(0xFF, 0x00, 0x00),
                        BlurRadius = 15,
                        ShadowDepth = 0,
                        Opacity = 0.8
                    };
                }

                Canvas.SetLeft(ellipse, node.X - 10);
                Canvas.SetTop(ellipse, node.Y - 10);
                Canvas.SetZIndex(ellipse, 10);

                GameCanvas.Children.Add(ellipse);
                _nodeVisuals[node.Id] = ellipse;
            }
        }

        
        private void DrawViruses()
        {
            if (_gameSession == null) return;

            foreach (var virus in _gameSession.Viruses)
            {
                Ellipse ellipse = new Ellipse
                {
                    Width = virus.Radius * 2,
                    Height = virus.Radius * 2,
                    Fill = new RadialGradientBrush
                    {
                        GradientStops = new GradientStopCollection
                        {
                            new GradientStop(Color.FromRgb(0xFF, 0x00, 0xFF), 0),
                            new GradientStop(Color.FromArgb(0x80, 0xFF, 0x00, 0xFF), 0.7),
                            new GradientStop(Colors.Transparent, 1)
                        }
                    },
                    Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Color.FromRgb(0xFF, 0x00, 0xFF),
                        BlurRadius = 20,
                        ShadowDepth = 0,
                        Opacity = 1
                    }
                };

                Canvas.SetLeft(ellipse, virus.X - virus.Radius);
                Canvas.SetTop(ellipse, virus.Y - virus.Radius);
                Canvas.SetZIndex(ellipse, 20);

                GameCanvas.Children.Add(ellipse);
                _virusVisuals[virus.Id] = ellipse;

               
                CreatePulseAnimation(ellipse);
            }
        }

        
        private void CreatePulseAnimation(Ellipse ellipse)
        {
            DoubleAnimation scaleAnimation = new DoubleAnimation
            {
                From = 1.0,
                To = 1.2,
                Duration = TimeSpan.FromSeconds(0.8),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            ScaleTransform scaleTransform = new ScaleTransform(1, 1);
            ellipse.RenderTransform = scaleTransform;
            ellipse.RenderTransformOrigin = new Point(0.5, 0.5);

            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        
        private void OnVirusMoved(object sender, VirusMovedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (_virusVisuals.TryGetValue(e.Virus.Id, out Ellipse ellipse))
                {
                    Canvas.SetLeft(ellipse, e.Virus.X - e.Virus.Radius);
                    Canvas.SetTop(ellipse, e.Virus.Y - e.Virus.Radius);
                }
            });
        }


        private void OnWireTouched(object sender, WireTouchedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                System.Diagnostics.Debug.WriteLine($"UI: OnWireTouched called for Wire ID: {e.Wire.Id}");
                System.Diagnostics.Debug.WriteLine($"    Wire coords: ({e.Wire.StartNode?.X}, {e.Wire.StartNode?.Y}) -> ({e.Wire.EndNode?.X}, {e.Wire.EndNode?.Y})");
                System.Diagnostics.Debug.WriteLine($"    Total wires in dictionary: {_wireVisuals.Count}");

                foreach (var kvp in _wireVisuals)
                {
                    System.Diagnostics.Debug.WriteLine($"    Dictionary wire ID: {kvp.Key}, Visual: ({kvp.Value.X1}, {kvp.Value.Y1}) -> ({kvp.Value.X2}, {kvp.Value.Y2})");
                }

                if (_wireVisuals.TryGetValue(e.Wire.Id, out Line line))
                {
                    System.Diagnostics.Debug.WriteLine($"    FOUND! Changing visual: ({line.X1}, {line.Y1}) -> ({line.X2}, {line.Y2})");

                    line.BeginAnimation(Line.OpacityProperty, null);

                    line.Stroke = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
                    line.StrokeDashArray = new DoubleCollection { 5, 5 };
                    line.Opacity = 0.5;

                    line.Effect = null;


                    DoubleAnimation blinkAnimation = new DoubleAnimation
                    {
                        From = 0.5,
                        To = 0.1,
                        Duration = TimeSpan.FromSeconds(0.2),
                        AutoReverse = true,
                        RepeatBehavior = new RepeatBehavior(4)
                    };
                    line.BeginAnimation(Line.OpacityProperty, blinkAnimation);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"    ERROR! Wire ID {e.Wire.Id} NOT FOUND in dictionary!");
                }
            });
        }    
       
        private void OnTimerTick(object sender, TimerTickEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                TimerText.Text = $"{e.RemainingTime.Minutes:D2}:{e.RemainingTime.Seconds:D2}";

                
                if (e.RemainingTime.TotalSeconds < 10)
                {
                    TimerText.Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
                }
            });
        }

       
        private void OnLevelCompleted(object sender, LevelCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                string message = e.Success
                    ? $"[УСПЕХ!] Взлом завершен за {e.ElapsedTime.Minutes:D2}:{e.ElapsedTime.Seconds:D2}"
                    : "[ПРОВАЛ!] Время истекло или цель не достигнута";

                MessageBoxResult result = MessageBox.Show(
                    message,
                    "Результат",
                    MessageBoxButton.OK,
                    e.Success ? MessageBoxImage.Information : MessageBoxImage.Warning
                );

                this.Close();
            });
        }

        
        private void OnWireConnected(object sender, WireConnectedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (!e.Success)
                {
                    StatusText.Text = "Ошибка: провода пересекаются!";
                    StatusText.Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
                    return;
                }

                StatusText.Text = "В процессе взлома...";
                StatusText.Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0x00));

                
                if (e.Wire.StartNode != null && e.Wire.EndNode != null)
                {
                    Line line = new Line
                    {
                        X1 = e.Wire.StartNode.X,
                        Y1 = e.Wire.StartNode.Y,
                        X2 = e.Wire.EndNode.X,
                        Y2 = e.Wire.EndNode.Y,
                        Stroke = new SolidColorBrush(Color.FromRgb(0x00, 0xFF, 0xFF)),
                        StrokeThickness = 3,
                        Effect = new System.Windows.Media.Effects.DropShadowEffect
                        {
                            Color = Color.FromRgb(0x00, 0xFF, 0xFF),
                            BlurRadius = 10,
                            ShadowDepth = 0,
                            Opacity = 0.7
                        }
                    };

                    Canvas.SetZIndex(line, 5);
                    GameCanvas.Children.Add(line);
                    _wireVisuals[e.Wire.Id] = line;
                }
            });
        }

        
        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_gameSession == null) return;

            Point pos = e.GetPosition(GameCanvas);
            
            _selectedNode = _gameSession.GridMap.FindNodeByCoordinates(pos.X, pos.Y);

            if (_selectedNode != null)
            {
                _isDragging = true;

               
                _temporaryLine = new Line
                {
                    X1 = _selectedNode.X,
                    Y1 = _selectedNode.Y,
                    X2 = pos.X,
                    Y2 = pos.Y,
                    Stroke = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0xFF, 0xFF)),
                    StrokeThickness = 2,
                    StrokeDashArray = new DoubleCollection { 5, 2 }
                };

                Canvas.SetZIndex(_temporaryLine, 15);
                GameCanvas.Children.Add(_temporaryLine);
            }
        }

        private void GameCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && _temporaryLine != null)
            {
                Point pos = e.GetPosition(GameCanvas);
                _temporaryLine.X2 = pos.X;
                _temporaryLine.Y2 = pos.Y;
            }
        }

        private void GameCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging || _selectedNode == null || _gameSession == null) return;

            
            if (_temporaryLine != null)
            {
                GameCanvas.Children.Remove(_temporaryLine);
                _temporaryLine = null;
            }

            Point pos = e.GetPosition(GameCanvas);
            
            Node endNode = _gameSession.GridMap.FindNodeByCoordinates(pos.X, pos.Y);

            if (endNode != null && endNode != _selectedNode)
            {
                
                _gameSession.TryConnectNodes(_selectedNode, endNode);
            }

            _isDragging = false;
            _selectedNode = null;
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_gameSession == null) return;

            if (_gameSession.IsRunning)
            {
                _gameSession.Pause();
                PauseButton.Content = "ПРОДОЛЖИТЬ";
                StatusText.Text = "ПАУЗА";
            }
            else
            {
                _gameSession.Resume();
                PauseButton.Content = "ПАУЗА";
                StatusText.Text = "В процессе взлома...";
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}