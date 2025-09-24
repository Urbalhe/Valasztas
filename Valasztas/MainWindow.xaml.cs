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

namespace Valasztas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

		private void btn_eredmeny_Click(object sender, RoutedEventArgs e)
		{
            string szin = "";
            if(rbRed.IsChecked == true)
            {
                szin = "Piros";
            }

            else if(rbGreen.IsChecked == true)
            {
                szin = "Zöld";
            }
            else if(rbBlue.IsChecked == true)
            {
                szin = "kék";
            }
            else
            {
                szin = "Nincs szín kiválastzva. ";
            }


            string hobbik = "";
            if(cbReading.IsChecked == true)
            {
                hobbik += "Olvasás ";
            }
            if(cbSport.IsChecked == true)
            {
                hobbik += "Sportoloás ";
            }
            if(cbMusic.IsChecked == true)
            {
                hobbik += "Zene ";
            }
            if (string.IsNullOrWhiteSpace(hobbik))
            {
                hobbik = "Nincs hobbi kiválasztva. ";
            }

            txt_eredmeny.Text = $"A kiválasztott szín: {szin}\nHobbi(k): {hobbik} ";
		}
	}
}