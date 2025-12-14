using DemoEx.Methods;
using DemoEx.Models;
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

namespace DemoEx
{
    /// <summary>
    /// Логика взаимодействия для DobavlenieRedaktirovanieZayavki.xaml
    /// </summary>
    public partial class DobavlenieRedaktirovanieZayavki : Window
    {
        public static PartnerProductsRequest currentPartnerProductsRequest { get; set; }
        public DobavlenieRedaktirovanieZayavki()
        {
            InitializeComponent();

            Methodi.UpdateZayavki(StackPanelAll);
        }

        private void ZayavkiPartnerov_Click(object sender, RoutedEventArgs e)
        {
            ZayavkiPartnerov zayavkiPartnerov = new ZayavkiPartnerov();
            zayavkiPartnerov.Show();
            this.Hide();
        }

        private void MainWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Hide();
        }

        private void RedaktirovanieSozdanieZayavki_Click(object sender, RoutedEventArgs e)
        {
            DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
            dobavlenieRedaktirovanieZayavki.Show();
            this.Hide();
        }

        private void Dobavlenie_Click(object sender, RoutedEventArgs e)
        {
            DobavlenieZayavki dobavlenieZayavki = new DobavlenieZayavki();
            dobavlenieZayavki.Show();
            this.Hide();
        }

        private void StackPanelAll_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using (ContextDb db  = new ContextDb())
            {
                if (StackPanelAll.SelectedItem != null)
                {
                    if (StackPanelAll.SelectedItem is ListBoxItem listBoxItem)
                    {
                        if (listBoxItem.Tag != null)
                        {
                            int recordId = (int)listBoxItem.Tag;

                            PartnerProductsRequest request = db.PartnerProductsRequests.Find(recordId);

                            if (request != null) 
                            {
                                currentPartnerProductsRequest = request;
                                MessageBox.Show($" {request.Id} \n {request.NaimenovaniePartnera} \n {request.Produkciya} \n {request.KolvoProdukcii} ");
                                RedaktirovanieZayavki redaktirovanieZayavki = new RedaktirovanieZayavki();
                                redaktirovanieZayavki.Show();
                                this.Hide();
                            }
                        }
                    }
                }
            }
        }
    }
}
