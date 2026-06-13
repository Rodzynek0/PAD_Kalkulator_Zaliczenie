using System;
using System.Windows;

namespace PAD_Kalkulator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private bool PobierzLiczby(out double l1, out double l2)
        {
            l1 = 0;
            l2 = 0;

            if (double.TryParse(txtLiczba1.Text, out l1) && double.TryParse(txtLiczba2.Text, out l2))
            {
                return true;
            }

            MessageBox.Show("Wpisz poprawne liczby!", "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (PobierzLiczby(out double l1, out double l2))
                lblWynik.Text = (l1 + l2).ToString();
        }
        private void btnOdejmij_Click(object sender, RoutedEventArgs e)
        {
            if (PobierzLiczby(out double l1, out double l2))
                lblWynik.Text = (l1 - l2).ToString();
        }
        private void btnPomnoz_Click(object sender, RoutedEventArgs e)
        {
            if (PobierzLiczby(out double l1, out double l2))
                lblWynik.Text = (l1 * l2).ToString();
        }
        private void btnPodziel_Click(object sender, RoutedEventArgs e)
        {
            if (PobierzLiczby(out double l1, out double l2))
            {
                if (l2 == 0)
                    MessageBox.Show("Nie można dzielić przez zero!", "Błąd matematyczny", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    lblWynik.Text = (l1 / l2).ToString();
            }
        }
    }
}