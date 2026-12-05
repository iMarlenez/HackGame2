using System.Windows;

namespace NetworkHackGame
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            
            int virusCount = 3;
            int timeLimit = 60;

            switch (DifficultyComboBox.SelectedIndex)
            {
                case 0: 
                    virusCount = 2;
                    timeLimit = 90;
                    break;
                case 1: 
                    virusCount = 3;
                    timeLimit = 60;
                    break;
                case 2: 
                    virusCount = 5;
                    timeLimit = 45;
                    break;
            }

            
            GameWindow gameWindow = new GameWindow(virusCount, timeLimit);
            gameWindow.Show();

            
            this.Hide();

            
            gameWindow.Closed += (s, args) => this.Show();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}