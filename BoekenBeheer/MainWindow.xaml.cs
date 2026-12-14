using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BoekenBeheer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> boeken = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_toevoegen(object sender, RoutedEventArgs e)
        {
            string titel = boekTitelTextBox.Text;
            string auteur = boekAuteurTextBox.Text;

            if (titel != "" && auteur != "")
            {
                string boek = titel + " - " + auteur;

                boeken.Add(boek);

                boekenListBox.Items.Add(boek);

                boekTitelTextBox.Clear();
                boekAuteurTextBox.Clear();
            }

        }

        private void btn_verwijderen(object sender, RoutedEventArgs e)
        {
            if (boekenListBox.SelectedItem != null)
                if (boekenListBox.SelectedItem != null)
                {
                    string boek = boekenListBox.SelectedItem.ToString();

                    boeken.Remove(boek);
                    boekenListBox.Items.Remove(boek);

                    MessageBox.Show("Boek is verwijderd!");
                }
        }
    }
} 