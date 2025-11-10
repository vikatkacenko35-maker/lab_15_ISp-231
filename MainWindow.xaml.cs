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

namespace lab_15_ISp_231
{
    public partial class MainWindow : Window
    {
        struct Address
        {
            public string Street;
            public int House;
            public int Apartment;
        }
        struct Client
        {
            public string FIO;
            public Address Address;
            public string CarBrand;
        }
        //массив клиентов 
        Client[] clients;
        Client[] audiClients;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dataGridViewAllClients.Rows.Add(
                TextBoxFIO.Text,
                TextBoxStreet.Text,
                TextBoxHouse.Text,
                string.IsNullOrWhiteSpace(TextBoxRoom.Text) ? "0" : TextBoxRoom.Text,
                TextBoxCar.Text
            );

            // Очистка полей ввода
            ClearInputFields();
        }
    }
    }
}