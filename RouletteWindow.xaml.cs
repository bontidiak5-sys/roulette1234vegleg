using System;
using System.Windows;
using System.Windows.Controls;

namespace roulette1234
{
    public partial class RouletteWindow : Window
    {
        int balance;
        int betAmount;
        Random rnd = new Random();

        public RouletteWindow()
        {
            InitializeComponent();
        }

        public RouletteWindow(int startBalance)
        {
            InitializeComponent();
            balance = startBalance;
            BalanceText.Text = $"Egyenleg: {balance} Ft";
        }

        private void Bet_Click(object sender, RoutedEventArgs e)
        {
            betAmount = int.Parse((sender as Button).Tag.ToString());
            ResultText.Text = $"Tét: {betAmount} Ft";
        }

        private void BetTarget_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selected =
                (BetTarget.SelectedItem as ComboBoxItem)?.Content.ToString();

            NumberBetBox.Visibility =
                selected == "Szám" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Spin_Click(object sender, RoutedEventArgs e)
        {
            if (BetTarget.SelectedItem == null || betAmount <= 0)
            {
                MessageBox.Show("Válassz tétet és célt!");
                return;
            }

            if (betAmount > balance)
            {
                MessageBox.Show("Nincs elég pénzed!");
                return;
            }

            int number = rnd.Next(0, 37);

            string color;
            if (number == 0)
                color = "Zöld";
            else if (number % 2 == 0)
                color = "Fekete";
            else
                color = "Piros";

            string selectedBet =
                (BetTarget.SelectedItem as ComboBoxItem).Content.ToString();

            bool win = false;
            int winMultiplier = 1;

            if (selectedBet == "Piros" && color == "Piros")
                win = true;
            else if (selectedBet == "Alatt(17)" && number >= 1 && number <= 16)
                win = true;
            else if (selectedBet == "Fölött(17)" && number >= 19 && number <= 36)
                win = true;
            else if (selectedBet == "Fekete" && color == "Fekete")
                win = true;
            else if (selectedBet == "Páros" && number != 0 && number % 2 == 0)
                win = true;
            else if (selectedBet == "Páratlan" && number % 2 == 1)
                win = true;
            else if (selectedBet == "Szám")
            {
                if (!int.TryParse(NumberBetBox.Text, out int chosenNumber)
                    || chosenNumber < 0 || chosenNumber > 36)
                {
                    MessageBox.Show("Adj meg egy számot 0 és 36 között!");
                    return;
                }

                if (chosenNumber == number)
                {
                    win = true;
                    winMultiplier = 35;
                }
            }

            if (win)
                balance += betAmount * winMultiplier;
            else
                balance -= betAmount;

            BalanceText.Text = $"Egyenleg: {balance} Ft";
            ResultText.Text =
                $"Szám: {number} | Szín: {color} – " +
                (win
                    ? $"NYERTÉL! (+{betAmount * winMultiplier} Ft)"
                    : "VESZTETTÉL");

            if (balance <= 0)
            {
                new EndWindow(
                    "Vesztettél 😢\nElfogyott az összes pénzed.",
                    balance
                ).Show();
                this.Close();
                return;
            }

            if (balance >= 1_000_000)
            {
                new EndWindow(
                    "🎉 Gratulálok!\nMegnyerted a MAX nyereményt!",
                    balance
                ).Show();
                this.Close();
                return;
            }
        }
        private void ExitGame_Click(object sender, RoutedEventArgs e)
        {
            EndWindow end = new EndWindow(
                "Kiléptél a játékból.",
                balance
            );

            end.Show();
            this.Close();
        }
    }
}
