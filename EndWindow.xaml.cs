using System.Windows;

namespace roulette1234
{
    public partial class EndWindow : Window
    {
        public EndWindow(string message, int currentBalance)
        {
            InitializeComponent();
            EndText.Text = message;
            BalanceText.Text = $"Ennyi pénzzel kilépsz: {currentBalance} Ft ?";
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
