using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace roulette1234
{
    /// <summary>
    /// Interaction logic for BalanceWindow.xaml
    /// </summary>
    public partial class BalanceWindow : Window
    {
        public BalanceWindow()
        {
            InitializeComponent();
        }
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(BalanceBox.Text, out int balance))
            {
                if (balance > 100000 || balance<1000)
                {
                    MessageBox.Show("Maximum 100 000 és minimum 1000 Ft lehet!");
                    return;
                }

                RouletteWindow rw = new RouletteWindow(balance);
                rw.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Érvényes számot adj meg!");
            }
        }
    }
}
