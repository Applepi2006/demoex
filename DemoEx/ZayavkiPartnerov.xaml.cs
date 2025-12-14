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
    /// Логика взаимодействия для ZayavkiPartnerov.xaml
    /// </summary>
    public partial class ZayavkiPartnerov : Window
    {
        //public void UpdateZayavki()
        //{
        //    using (ContextDb db = new ContextDb())
        //    {
        //        var query = from zakaz in db.PartnerProductsRequests
        //                    join partner in db.Partnerss on zakaz.NaimenovaniePartnera equals partner.NaimenovaniePartnera
        //                    join produkciya in db.Productss on zakaz.Produkciya equals produkciya.NaimenovanieProdukcii
        //                    select new
        //                    {
        //                        partner.TipPartnera,
        //                        zakaz.NaimenovaniePartnera,
        //                        partner.YuridicheskiiAdresPartnera,
        //                        partner.TelephonPartnera,
        //                        partner.Reiting,
        //                        Stoimost = zakaz.KolvoProdukcii * produkciya.MinStoimostDlyaPartnera
        //                    };
        //        foreach (var item in query)
        //        {
        //            Border BorderMain = new Border();
        //            StackPanel StackPanelMain = new StackPanel();
        //            StackPanel StackPanelLeft = new StackPanel();
        //            Label TipAndNaimenovanie = new Label();
        //            Label YurAdsress = new Label();
        //            Label Nomer = new Label();
        //            Label Rating = new Label();
        //            StackPanel StackPanelRight = new StackPanel();
        //            Label Stoimost = new Label();

        //            BorderMain.Width = 1400;
        //            BorderMain.Height = 250;
        //            BorderMain.BorderBrush = Brushes.Black;
        //            BorderMain.BorderThickness = new Thickness(2);
        //            BorderMain.Margin = new Thickness(15);

        //            TipAndNaimenovanie.Width = 1000;
        //            TipAndNaimenovanie.Content = $"{item.TipPartnera} | {item.NaimenovaniePartnera}";
        //            TipAndNaimenovanie.FontSize = 20;
        //            TipAndNaimenovanie.Margin = new Thickness(20, 10, 0, 0);

        //            YurAdsress.Content = $"{item.YuridicheskiiAdresPartnera}";
        //            YurAdsress.FontSize = 20;
        //            YurAdsress.Margin = new Thickness(20, 0, 0, 0);

        //            Nomer.Content = $"{item.TelephonPartnera}";
        //            Nomer.FontSize = 20;
        //            Nomer.Margin = new Thickness(20, 0, 0, 0);

        //            Rating.Content = $"{item.Reiting}";
        //            Rating.FontSize = 20;
        //            Rating.Margin = new Thickness(20, 0, 0, 0);

        //            Stoimost.Content = $"{item.Stoimost:F2}";
        //            Stoimost.FontSize = 20;
        //            Stoimost.Margin = new Thickness(20, 0, 0, 0);

        //            StackPanelLeft.Children.Add(TipAndNaimenovanie);
        //            StackPanelLeft.Children.Add(YurAdsress);
        //            StackPanelLeft.Children.Add(Nomer);
        //            StackPanelLeft.Children.Add(Rating);

        //            StackPanelRight.Children.Add(Stoimost);

        //            StackPanelMain.Children.Add(StackPanelLeft);
        //            StackPanelMain.Children.Add(StackPanelRight);
        //            StackPanelMain.Orientation = Orientation.Horizontal;
        //            StackPanelLeft.Width = 1000;

        //            BorderMain.Child = StackPanelMain;


        //            StackPanelAll.Items.Add(BorderMain);
        //        }
        //    }
        //}

        
        public ZayavkiPartnerov()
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
    }
}
