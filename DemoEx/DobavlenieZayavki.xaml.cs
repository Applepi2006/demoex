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
    /// Логика взаимодействия для DobavlenieZayavki.xaml
    /// </summary>
    public partial class DobavlenieZayavki : Window
    {
        public DobavlenieZayavki()
        {
            InitializeComponent();
            using (ContextDb db = new ContextDb())
            {
                var query = from produkciya in db.Productss
                            select produkciya;
                foreach (var produkciya in query)
                {
                    ProdukciyaComboBox.Items.Add(produkciya.NaimenovanieProdukcii);
                }
            }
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

        private void Sohranenie_Click(object sender, RoutedEventArgs e)
        {
            bool Rezultat = Methodi.ProverkaPoleiZayavki(TipPartneraComboBox, NaimenovaniePartneraTextBox, DirektorTextBox, YuridicheskiiAdresPartneraTextBox, ElPochtaPartneraTextBox, TelephonPartneraTextBox, ReitingTextBox, ProdukciyaComboBox, KolvoProdukciiTextBox);
            if (Rezultat == false)
            {
                return;
            }

            using (ContextDb db = new ContextDb())
            {
                var query = from partner in db.Partnerss
                            where TipPartneraComboBox.Text == partner.TipPartnera &&
                            NaimenovaniePartneraTextBox.Text == partner.NaimenovaniePartnera &&
                            DirektorTextBox.Text == partner.Direktor &&
                            YuridicheskiiAdresPartneraTextBox.Text == partner.YuridicheskiiAdresPartnera &&
                            ElPochtaPartneraTextBox.Text == partner.ElPochtaPartnera &&
                            TelephonPartneraTextBox.Text == partner.TelephonPartnera &&
                            ReitingTextBox.Text == partner.Reiting
                            select partner;
                var Partner = query.FirstOrDefault();
                //Создание новой заявки. Снового партнера, если партнер по введенным полям не был найден
                if (Partner != null)
                {
                    PartnerProductsRequest partnerProductsRequest = new PartnerProductsRequest();
                    partnerProductsRequest.NaimenovaniePartnera = NaimenovaniePartneraTextBox.Text;
                    partnerProductsRequest.Produkciya = ProdukciyaComboBox.Text;
                    partnerProductsRequest.KolvoProdukcii = Convert.ToInt32(KolvoProdukciiTextBox.Text);

                    db.PartnerProductsRequests.Add(partnerProductsRequest);
                }
                else
                {
                    Partners NewPartner = new Partners();

                    NewPartner.TipPartnera = TipPartneraComboBox.Text;
                    NewPartner.NaimenovaniePartnera = NaimenovaniePartneraTextBox.Text;
                    NewPartner.Direktor = DirektorTextBox.Text;
                    NewPartner.YuridicheskiiAdresPartnera = YuridicheskiiAdresPartneraTextBox.Text;
                    NewPartner.ElPochtaPartnera = ElPochtaPartneraTextBox.Text;
                    NewPartner.TelephonPartnera = TelephonPartneraTextBox.Text;
                    NewPartner.Reiting = ReitingTextBox.Text;

                    PartnerProductsRequest partnerProductsRequest = new PartnerProductsRequest();
                    partnerProductsRequest.NaimenovaniePartnera = NaimenovaniePartneraTextBox.Text;
                    partnerProductsRequest.Produkciya = ProdukciyaComboBox.Text;
                    partnerProductsRequest.KolvoProdukcii = Convert.ToInt32(KolvoProdukciiTextBox.Text);

                    db.Partnerss.Add(NewPartner);
                    db.PartnerProductsRequests.Add(partnerProductsRequest);
                }

                db.SaveChanges();

                DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
                dobavlenieRedaktirovanieZayavki.Show();
                this.Hide();
            }
        }

        private void Otmenenie_Click(object sender, RoutedEventArgs e)
        {
            DobavlenieRedaktirovanieZayavki dobavlenieRedaktirovanieZayavki = new DobavlenieRedaktirovanieZayavki();
            dobavlenieRedaktirovanieZayavki.Show();
            this.Hide();
        }

        private void ProdukciyaComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProdukciyaComboBox.SelectedItem == null) return;

            using (ContextDb db = new ContextDb())
            {
                string NaimenovanieProdukcii = ProdukciyaComboBox.SelectedItem.ToString();
                var query = from product in db.Productss
                            where product.NaimenovanieProdukcii == NaimenovanieProdukcii
                            select product;

                var item = query.FirstOrDefault();
                if (item != null)
                {
                    MinStoimostTextBlock.Text = $"Стоимость за единицу: {item.MinStoimostDlyaPartnera:F2}";
                }
            }
        }
    }
}
